using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NetTopologySuite.Geometries;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Support;

public sealed record ReportResult(Guid IncidentId, string Status, string? Reason, IReadOnlyList<ProposalDto> Proposals);
public sealed record AcceptResult(Guid ReplacementReservationId, string NavigationUrl, string? AccessInstructions);

/// <summary>Logika zgłoszenia „miejsce zajęte” (WF-01 … WF-04, RB-01 … RB-06).</summary>
public sealed class IncidentService(
    SpotlessDbContext db, ReplacementFinder finder, PhotoStore photos, IOptions<SupportOptions> options)
{
    /// <summary>WF-01 + WF-02 + WF-03: przyjęcie zgłoszenia, zawieszenie miejsca, propozycje.</summary>
    public async Task<ReportResult> ReportAsync(
        Guid userId, Guid reservationId, IFormFile photo, double? lat, double? lng, double? accuracyM,
        CancellationToken ct)
    {
        var o = options.Value;
        var now = DateTimeOffset.UtcNow;

        var r = await db.Reservations.FirstOrDefaultAsync(x => x.Id == reservationId && x.DriverId == userId, ct)
                ?? throw new SupportException(404, "Nie znaleziono rezerwacji.");

        if (r.Status is not (ReservationStatus.Paid or ReservationStatus.Active))
            throw new SupportException(400, "Zgłosić można tylko opłaconą, aktywną rezerwację.");

        var alreadyOpen = await db.Incidents.AnyAsync(i => i.ReservationId == r.Id
            && i.Type == IncidentType.SpotOccupied
            && (i.Status == IncidentStatus.Open || i.Status == IncidentStatus.ProposalOffered
                || i.Status == IncidentStatus.Escalated), ct);
        if (alreadyOpen) throw new SupportException(409, "To miejsce jest już zgłoszone.");

        // RB-01: od 15 min przed początkiem do końca rezerwacji
        if (!o.SkipTimeCheck && (now < r.StartsAt.AddMinutes(-o.ReportBeforeStartMin) || now > r.EndsAt))
            throw new SupportException(400,
                $"Zgłoszenie możliwe od {o.ReportBeforeStartMin} min przed początkiem do końca rezerwacji.");

        // RB-01: telefon ≤ 100 m od miejsca (liczy PostGIS)
        Point? phone = lat is double la && lng is double ln ? new Point(ln, la) { SRID = 4326 } : null;
        string? reason = null;
        if (phone is not null)
        {
            var distance = await db.Spots.Where(s => s.Id == r.SpotId)
                .Select(s => s.Location.Distance(phone)).FirstAsync(ct);
            if (distance > o.MaxReporterDistanceM)
                throw new SupportException(400,
                    $"Podejdź do zarezerwowanego miejsca (jesteś ok. {Math.Round(distance)} m, maks. {o.MaxReporterDistanceM} m).");
        }
        // brak GPS albo słaba dokładność (np. garaż podziemny) → nie odrzucamy, tylko do konsultanta
        if (phone is null || accuracyM is null || accuracyM > o.MaxGpsAccuracyM)
            reason = "Brak dokładnej lokalizacji GPS";

        // RB-05: maks. 2 zgłoszenia obsłużone automatycznie w ciągu 30 dni
        var since = now.AddDays(-30);
        var automatic = await db.Incidents.CountAsync(i => i.ResolvedBy == IncidentResolver.System
            && i.CreatedAt > since
            && db.Reservations.Any(x => x.Id == i.ReservationId && x.DriverId == userId), ct);
        if (automatic >= o.AutoLimitPer30Days)
            reason = "Przekroczony limit zgłoszeń obsługiwanych automatycznie (RB-05)";

        var (path, sha256) = await photos.SaveAsync(userId, photo, ct);

        var incident = new Incident
        {
            ReservationId = r.Id,
            Type = IncidentType.SpotOccupied,
            Status = IncidentStatus.Open,
            Location = phone,
            LocationAccuracyM = accuracyM,
        };
        db.Incidents.Add(incident);
        db.Photos.Add(new Photo
        {
            ReservationId = r.Id,
            IncidentId = incident.Id,
            Stage = PhotoStage.Incident,
            StorageUrl = path,
            Sha256 = sha256,
            TakenAt = now,
            Location = phone,
        });

        // RB-06: zgłoszone miejsce znika z wyszukiwarki
        var spot = await db.Spots.FirstAsync(s => s.Id == r.SpotId, ct);
        spot.Status = SpotStatus.Suspended;

        IReadOnlyList<ProposalDto> proposals = [];
        if (reason is null)
        {
            proposals = await finder.FindAsync(r, ct);
            if (proposals.Count == 0) reason = "Brak wolnych miejsc w promieniu";
        }

        incident.Status = reason is null ? IncidentStatus.ProposalOffered : IncidentStatus.Escalated;
        incident.EscalationReason = reason;
        await db.SaveChangesAsync(ct);

        return new ReportResult(incident.Id, incident.Status.ToString(), reason, proposals);
    }

    /// <summary>Odświeżenie propozycji (np. gdy ktoś zajął pierwszą).</summary>
    public async Task<IReadOnlyList<ProposalDto>> ProposalsAsync(Guid userId, bool isStaff, Guid incidentId, CancellationToken ct)
    {
        var (incident, r) = await LoadAsync(userId, isStaff, incidentId, ct);
        if (incident.Status is not (IncidentStatus.ProposalOffered or IncidentStatus.Escalated)) return [];
        return await finder.FindAsync(r, ct);
    }

    /// <summary>WF-04 + RB-04: darmowa rezerwacja zastępcza i zwrot za pierwotne miejsce.</summary>
    public async Task<AcceptResult> AcceptAsync(Guid userId, bool isStaff, Guid incidentId, Guid spotId, CancellationToken ct)
    {
        var (incident, r) = await LoadAsync(userId, isStaff, incidentId, ct);
        if (incident.Status is not (IncidentStatus.ProposalOffered or IncidentStatus.Escalated))
            throw new SupportException(409, "To zgłoszenie jest już zamknięte.");

        // ponowne sprawdzenie – miejsce mogło się właśnie zająć
        var stillFree = (await finder.FindAsync(r, ct)).Any(p => p.SpotId == spotId);
        if (!stillFree && !isStaff)
            throw new SupportException(409, "To miejsce nie jest już dostępne. Odśwież propozycje.");

        var spot = await db.Spots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == spotId, ct)
                   ?? throw new SupportException(404, "Nie znaleziono miejsca.");

        var now = DateTimeOffset.UtcNow;
        var replacement = new Reservation
        {
            DriverId = r.DriverId,
            VehicleId = r.VehicleId,
            SpotId = spotId,
            StartsAt = r.StartsAt > now ? r.StartsAt : now,
            EndsAt = r.EndsAt,
            Status = ReservationStatus.Paid,
            Type = ReservationType.Replacement,
            Price = 0,
            OriginalReservationId = r.Id,
        };
        db.Reservations.Add(replacement);

        incident.Status = IncidentStatus.Resolved;
        incident.ReplacementReservationId = replacement.Id;
        incident.ResolvedBy = isStaff && r.DriverId != userId ? IncidentResolver.Consultant : IncidentResolver.System;
        incident.ResolvedById = incident.ResolvedBy == IncidentResolver.Consultant ? userId : null;
        incident.ResolvedAt = now;

        // RB-04: kierowca nie płaci za miejsce zastępcze, a za pierwotne dostaje pełny zwrot
        if (r.Price > 0)
        {
            var method = await db.Payments
                .Where(p => p.ReservationId == r.Id && p.Operation == PaymentOperation.Charge)
                .Select(p => (PaymentMethod?)p.Method)
                .FirstOrDefaultAsync(ct) ?? PaymentMethod.Card;
            db.Payments.Add(new Payment
            {
                ReservationId = r.Id,
                Operation = PaymentOperation.Refund,
                Amount = r.Price,
                Method = method,
                Status = PaymentStatus.Pending,            // zwrot wykona operator płatności (Wiktor)
                IdempotencyKey = $"refund-incident-{incident.Id}",
            });
        }
        r.Status = ReservationStatus.Cancelled;

        // TODO (Bartosz, moduł Access): uprawnienie wjazdu dla rezerwacji zastępczej (WF-01 Osoby 4)
        await db.SaveChangesAsync(ct);

        var url = $"https://www.google.com/maps/dir/?api=1&destination={Coord(spot.Location.Y)},{Coord(spot.Location.X)}";
        return new AcceptResult(replacement.Id, url, spot.AccessInstructions);
    }

    private async Task<(Incident Incident, Reservation Reservation)> LoadAsync(
        Guid userId, bool isStaff, Guid incidentId, CancellationToken ct)
    {
        var incident = await db.Incidents.FirstOrDefaultAsync(i => i.Id == incidentId, ct)
                       ?? throw new SupportException(404, "Nie znaleziono zgłoszenia.");
        var r = await db.Reservations.FirstAsync(x => x.Id == incident.ReservationId, ct);
        if (r.DriverId != userId && !isStaff) throw new SupportException(403, "To nie Twoje zgłoszenie.");
        return (incident, r);
    }

    private static string Coord(double v) => v.ToString("0.000000", System.Globalization.CultureInfo.InvariantCulture);
}
