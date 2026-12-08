using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Search;

/// <summary>Moduł Osoby 1 (Wiktor). Rejestracja w Program.cs: builder.Services.AddSearchModule();</summary>
public static class SearchModule
{
    public static IServiceCollection AddSearchModule(this IServiceCollection services) =>
        services.AddScoped<SpotSearch>();
}

public sealed record SpotOfferDto(
    Guid SpotId, Guid ParkingId, string ParkingName, string Address, string Number, string? Floor,
    SpotType Type, int? MaxHeightCm, double Lat, double Lng, double DistanceM, int WalkMinutes,
    decimal HourlyRate, decimal TotalPrice, decimal Deposit, string? AccessInstructions);

/// <summary>
/// WF-01 + WF-02: wolne miejsca w promieniu od celu, posortowane wg dojścia pieszo, maks. 20.
/// Odległość liczy PostGIS (geography = metry), dostępność – <see cref="SearchRules.IsFree"/>.
/// </summary>
public sealed class SpotSearch(SpotlessDbContext db)
{
    public async Task<IReadOnlyList<SpotOfferDto>> SearchAsync(
        SearchQuery q, DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;
        var target = new Point(q.Lng, q.Lat) { SRID = 4326 }; // najpierw długość!

        // 1) Kandydaci w promieniu z filtrami (28.10: typ miejsca, wysokość auta).
        //    Pula awaryjna jest tylko dla miejsc zastępczych Osoby 5.
        var candidates = await db.Spots.AsNoTracking()
            .Where(s => s.Status == SpotStatus.Active
                        && !s.IsEmergencyPool
                        && s.Location.IsWithinDistance(target, q.RadiusM)
                        && (q.Type == null || s.Type == q.Type)
                        && (q.VehicleHeightCm == null || s.MaxHeightCm == null || s.MaxHeightCm >= q.VehicleHeightCm))
            .Select(s => new
            {
                s.Id, s.ParkingId, s.Number, s.Floor, s.Type, s.MaxHeightCm, s.Location,
                s.HourlyRate, s.Deposit, s.BufferMinutes, s.AccessInstructions,
                ParkingName = s.Parking.Name, s.Parking.Address,
                Distance = s.Location.Distance(target),
            })
            .ToListAsync(ct);
        if (candidates.Count == 0) return [];

        // 2) Okna i rezerwacje kandydatów w tym czasie (z zapasem na bufor). Npgsql przyjmuje tylko UTC.
        var ids = candidates.Select(c => c.Id).ToList();
        var margin = TimeSpan.FromMinutes(candidates.Max(c => c.BufferMinutes));
        var lo = from.ToUniversalTime() - margin;
        var hi = to.ToUniversalTime() + margin;

        var windows = (await db.AvailabilityWindows.AsNoTracking()
                .Where(w => ids.Contains(w.SpotId) && w.From < hi && w.To > lo)
                .ToListAsync(ct))
            .ToLookup(w => w.SpotId);

        var reservations = (await db.Reservations.AsNoTracking()
                .Where(r => ids.Contains(r.SpotId)
                            && (r.Status == ReservationStatus.PendingPayment
                                || r.Status == ReservationStatus.Paid
                                || r.Status == ReservationStatus.Active)
                            && r.StartsAt < hi && r.EndsAt > lo)
                .ToListAsync(ct))
            .ToLookup(r => r.SpotId);

        // 3) Tylko miejsca wolne w całym przedziale (RB-01), najbliższe najpierw.
        return candidates
            .Where(c => SearchRules.IsFree(from, to, c.BufferMinutes, windows[c.Id], reservations[c.Id], now))
            .OrderBy(c => c.Distance)
            .Take(SearchRules.MaxResults)
            .Select(c => new SpotOfferDto(
                c.Id, c.ParkingId, c.ParkingName, c.Address, c.Number, c.Floor, c.Type, c.MaxHeightCm,
                c.Location.Y, c.Location.X, Math.Round(c.Distance), SearchRules.WalkMinutes(c.Distance),
                c.HourlyRate, SearchRules.TotalPrice(c.HourlyRate, from, to), c.Deposit, c.AccessInstructions))
            .ToList();
    }
}
