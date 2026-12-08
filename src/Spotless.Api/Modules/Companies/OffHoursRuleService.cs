using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Companies;

public class OffHoursRuleService(
    SpotlessDbContext db,
    IOptions<CompanyOptions> options)
{
    private readonly CompanyOptions _options = options.Value;

    public async Task<OffHoursRuleResponse> ConfigureRuleAsync(
        Guid companyId,
        ConfigureOffHoursRuleRequest request,
        CancellationToken ct = default)
    {
        if (request.WorkDayEnd <= request.WorkDayStart)
            throw new ArgumentException("Godzina zakończenia pracy musi być późniejsza niż godzina rozpoczęcia.");

        if (request.HourlyRate < 0)
            throw new ArgumentException("Stawka godzinowa nie może być ujemna.");

        var company = await db.Companies.FirstOrDefaultAsync(c => c.Id == companyId, ct)
            ?? throw new KeyNotFoundException($"Nie znaleziono firmy o ID: {companyId}");

        var preBuffer = request.PreWorkBufferMinutes ?? _options.DefaultPreWorkBufferMinutes;
        var postBuffer = request.PostWorkBufferMinutes ?? _options.DefaultPostWorkBufferMinutes;

        var spotsQuery = db.Spots
            .Include(s => s.Parking)
            .Where(s => s.Parking.CompanyId == companyId && s.Status == SpotStatus.Active);

        if (request.SpotIds is { Count: > 0 })
            spotsQuery = spotsQuery.Where(s => request.SpotIds.Contains(s.Id));

        var spots = await spotsQuery.ToListAsync(ct);
        if (spots.Count == 0)
            throw new InvalidOperationException("Firma nie posiada aktywnych miejsc parkingowych do skonfigurowania.");

        var spotIds = spots.Select(s => s.Id).ToList();
        var nowUtc = DateTimeOffset.UtcNow;

        // 1. Usuwamy przyszłe okna wygenerowane wcześniej regułą firmy (nie ruszamy rezerwacji)
        var oldFutureWindows = await db.AvailabilityWindows
            .Where(w => spotIds.Contains(w.SpotId)
                        && w.Source == AvailabilitySource.CompanyRule
                        && w.To > nowUtc)
            .ToListAsync(ct);

        db.AvailabilityWindows.RemoveRange(oldFutureWindows);

        // 2. Aktualizujemy stawkę godzinową na objętych miejscach
        foreach (var spot in spots)
        {
            spot.HourlyRate = request.HourlyRate;
        }

        // 3. Wyliczamy przedziały czasowe poza godzinami pracy na kolejne HorizonDays dni
        var tz = ResolveTimeZone(_options.TimeZoneId);
        var localNow = TimeZoneInfo.ConvertTime(nowUtc, tz);
        var startDate = DateOnly.FromDateTime(localNow.DateTime);
        var endDate = startDate.AddDays(_options.HorizonDays);

        var rawIntervals = BuildOffHoursIntervals(
            startDate,
            endDate,
            request.WorkDayStart,
            request.WorkDayEnd,
            request.WorkDays.ToHashSet(),
            request.AllowFullWeekends,
            preBuffer,
            postBuffer,
            tz,
            nowUtc);

        var ruleDescriptor = $"OFF_HOURS:{request.WorkDayStart:HH\\:mm}-{request.WorkDayEnd:HH\\:mm};BUF:{preBuffer}/{postBuffer};WKND:{request.AllowFullWeekends}";

        var newWindows = new List<AvailabilityWindow>(spots.Count * rawIntervals.Count);
        foreach (var spot in spots)
        {
            foreach (var (fromUtc, toUtc) in rawIntervals)
            {
                newWindows.Add(new AvailabilityWindow
                {
                    SpotId = spot.Id,
                    From = fromUtc,
                    To = toUtc,
                    Kind = AvailabilityKind.Available,
                    Source = AvailabilitySource.CompanyRule,
                    RecurrenceRule = ruleDescriptor
                });
            }
        }

        await db.AvailabilityWindows.AddRangeAsync(newWindows, ct);
        await db.SaveChangesAsync(ct);

        return new OffHoursRuleResponse(
            CompanyId: company.Id,
            CompanyName: company.Name,
            WorkDayStart: request.WorkDayStart,
            WorkDayEnd: request.WorkDayEnd,
            WorkDays: request.WorkDays,
            AllowFullWeekends: request.AllowFullWeekends,
            HourlyRate: request.HourlyRate,
            PreWorkBufferMinutes: preBuffer,
            PostWorkBufferMinutes: postBuffer,
            AffectedSpotsCount: spots.Count,
            GeneratedWindowsCount: newWindows.Count,
            GeneratedUntilUtc: rawIntervals.Count > 0 ? rawIntervals[^1].To : nowUtc
        );
    }

    public async Task<ActiveWindowsSummaryResponse> GetActiveRuleSummaryAsync(
        Guid companyId,
        CancellationToken ct = default)
    {
        var companyExists = await db.Companies.AnyAsync(c => c.Id == companyId, ct);
        if (!companyExists)
            throw new KeyNotFoundException($"Nie znaleziono firmy o ID: {companyId}");

        var nowUtc = DateTimeOffset.UtcNow;

        var spots = await db.Spots
            .Include(s => s.Parking)
            .Where(s => s.Parking.CompanyId == companyId && s.Status == SpotStatus.Active)
            .ToListAsync(ct);

        var spotIds = spots.Select(s => s.Id).ToList();

        var futureWindows = await db.AvailabilityWindows
            .Include(w => w.Spot)
            .Where(w => spotIds.Contains(w.SpotId)
                        && w.Source == AvailabilitySource.CompanyRule
                        && w.To > nowUtc)
            .OrderBy(w => w.From)
            .ToListAsync(ct);

        var preview = futureWindows
            .Take(10)
            .Select(w => new WindowSampleDto(w.SpotId, w.Spot.Number, w.From, w.To))
            .ToList();

        return new ActiveWindowsSummaryResponse(
            CompanyId: companyId,
            TotalActiveSpots: spots.Count,
            TotalFutureWindows: futureWindows.Count,
            CurrentRecurrenceRule: futureWindows.FirstOrDefault()?.RecurrenceRule,
            CurrentHourlyRate: spots.FirstOrDefault()?.HourlyRate ?? 0m,
            UpcomingWindowsPreview: preview
        );
    }

    public async Task<int> DisableRuleAsync(Guid companyId, CancellationToken ct = default)
    {
        var nowUtc = DateTimeOffset.UtcNow;

        var windowsToRemove = await db.AvailabilityWindows
            .Include(w => w.Spot)
            .ThenInclude(s => s.Parking)
            .Where(w => w.Spot.Parking.CompanyId == companyId
                        && w.Source == AvailabilitySource.CompanyRule
                        && w.To > nowUtc)
            .ToListAsync(ct);

        db.AvailabilityWindows.RemoveRange(windowsToRemove);
        await db.SaveChangesAsync(ct);

        return windowsToRemove.Count;
    }

    /// <summary>
    /// Buduje ciągłe przedziały czasu poza godzinami pracy biura i scala sąsiadujące okna (np. piątek wieczór + cały weekend + poniedziałek rano).
    /// </summary>
    private static List<(DateTimeOffset From, DateTimeOffset To)> BuildOffHoursIntervals(
        DateOnly startDate,
        DateOnly endDate,
        TimeOnly workStart,
        TimeOnly workEnd,
        HashSet<DayOfWeek> workDays,
        bool allowFullWeekends,
        int preBufferMin,
        int postBufferMin,
        TimeZoneInfo tz,
        DateTimeOffset minFromUtc)
    {
        var dailyFreeSegments = new List<(DateTimeOffset From, DateTimeOffset To)>();

        for (var day = startDate; day <= endDate; day = day.AddDays(1))
        {
            var dayStartLocal = day.ToDateTime(TimeOnly.MinValue);
            var nextDayStartLocal = day.AddDays(1).ToDateTime(TimeOnly.MinValue);

            var dayStartUtc = ToUtcOffset(dayStartLocal, tz);
            var nextDayStartUtc = ToUtcOffset(nextDayStartLocal, tz);

            if (workDays.Contains(day.DayOfWeek))
            {
                // Dzień roboczy: wolne od 00:00 do (WorkStart - preBuffer) oraz od (WorkEnd + postBuffer) do 24:00
                var morningEndLocal = day.ToDateTime(workStart).AddMinutes(-preBufferMin);
                var eveningStartLocal = day.ToDateTime(workEnd).AddMinutes(postBufferMin);

                var morningEndUtc = ToUtcOffset(morningEndLocal, tz);
                var eveningStartUtc = ToUtcOffset(eveningStartLocal, tz);

                if (morningEndUtc > dayStartUtc)
                    dailyFreeSegments.Add((dayStartUtc, morningEndUtc));

                if (nextDayStartUtc > eveningStartUtc)
                    dailyFreeSegments.Add((eveningStartUtc, nextDayStartUtc));
            }
            else if (allowFullWeekends)
            {
                // Dzień wolny od pracy (np. weekend): dostępne całą dobę 00:00 - 24:00
                dailyFreeSegments.Add((dayStartUtc, nextDayStartUtc));
            }
        }

        // Scalanie ciągłych okien (np. piątek 16:15 -> poniedziałek 07:00 jako jedno ciągłe okno)
        var merged = new List<(DateTimeOffset From, DateTimeOffset To)>();
        foreach (var seg in dailyFreeSegments)
        {
            if (seg.To <= minFromUtc)
                continue;

            var clampedFrom = seg.From < minFromUtc ? minFromUtc : seg.From;
            if (clampedFrom >= seg.To)
                continue;

            if (merged.Count > 0 && merged[^1].To == clampedFrom)
            {
                merged[^1] = (merged[^1].From, seg.To);
            }
            else
            {
                merged.Add((clampedFrom, seg.To));
            }
        }

        return merged;
    }

    private static DateTimeOffset ToUtcOffset(DateTime unspecifiedLocal, TimeZoneInfo tz)
    {
        var offset = tz.GetUtcOffset(unspecifiedLocal);
        return new DateTimeOffset(unspecifiedLocal, offset).ToUniversalTime();
    }

    private static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
        }
    }
}
