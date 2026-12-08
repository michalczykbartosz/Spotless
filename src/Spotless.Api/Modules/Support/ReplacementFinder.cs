using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Support;

public sealed record ProposalDto(
    Guid SpotId, string ParkingName, string Address, string Number, double DistanceM,
    double Lat, double Lng, bool EmergencyPool, string? AccessInstructions);

/// <summary>
/// WF-03: dobór miejsca zastępczego.
/// RB-02: miejsce aktywne, wolne przez cały pozostały czas rezerwacji + bufor właściciela, ≤ 500 m w linii prostej.
/// RB-03: najpierw pula ogólna rosnąco po odległości; pula awaryjna tylko, gdy ogólna nic nie dała; maks. 3.
/// Odległość liczy PostGIS (ST_DWithin / ST_Distance na geography = metry).
/// </summary>
public sealed class ReplacementFinder(SpotlessDbContext db, IOptions<SupportOptions> options)
{
    public async Task<IReadOnlyList<ProposalDto>> FindAsync(Reservation original, CancellationToken ct = default)
    {
        var o = options.Value;
        var now = DateTimeOffset.UtcNow;
        var from = original.StartsAt > now ? original.StartsAt : now;
        var to = original.EndsAt;
        if (to <= from) return [];

        var origin = await db.Spots.Where(s => s.Id == original.SpotId).Select(s => s.Location).FirstAsync(ct);

        // 1) Kandydaci w promieniu (liczy baza)
        var candidates = await db.Spots.AsNoTracking()
            .Where(s => s.Status == SpotStatus.Active
                        && s.Id != original.SpotId
                        && s.Location.IsWithinDistance(origin, o.ReplacementRadiusM))
            .Select(s => new
            {
                s.Id, s.Number, s.IsEmergencyPool, s.BufferMinutes, s.AccessInstructions, s.Location,
                ParkingName = s.Parking.Name, ParkingAddress = s.Parking.Address,
                Distance = s.Location.Distance(origin),
            })
            .ToListAsync(ct);
        if (candidates.Count == 0) return [];

        var ids = candidates.Select(c => c.Id).ToList();
        var windowEnd = to.AddMinutes(180); // bufor właściciela to maks. kilka godzin

        // 2) Okna dostępności i blokady kandydatów w tym czasie
        var windows = await db.AvailabilityWindows.AsNoTracking()
            .Where(w => ids.Contains(w.SpotId) && w.From < windowEnd && w.To > from)
            .ToListAsync(ct);

        // 3) Miejsca zajęte przez inne rezerwacje w tym czasie
        var busy = await db.Reservations.AsNoTracking()
            .Where(r => ids.Contains(r.SpotId)
                        && (r.Status == ReservationStatus.PendingPayment
                            || r.Status == ReservationStatus.Paid
                            || r.Status == ReservationStatus.Active)
                        && r.StartsAt < to && r.EndsAt > from)
            .Select(r => r.SpotId)
            .Distinct()
            .ToListAsync(ct);

        var free = candidates.Where(c =>
                !busy.Contains(c.Id)
                && !windows.Any(w => w.SpotId == c.Id && w.Kind == AvailabilityKind.Blocked && w.From < to && w.To > from)
                // pula awaryjna jest trzymana właśnie na takie sytuacje – nie wymaga okna dostępności
                && (c.IsEmergencyPool || windows.Any(w => w.SpotId == c.Id
                                                        && w.Kind == AvailabilityKind.Available
                                                        && w.From <= from
                                                        && w.To >= to.AddMinutes(c.BufferMinutes))))
            .ToList();

        var general = free.Where(c => !c.IsEmergencyPool).ToList();
        var pool = general.Count > 0 ? general : free; // RB-03

        return pool
            .OrderBy(c => c.Distance)
            .Take(o.MaxProposals)
            .Select(c => new ProposalDto(
                c.Id, c.ParkingName, c.ParkingAddress, c.Number, Math.Round(c.Distance),
                c.Location.Y, c.Location.X, c.IsEmergencyPool, c.AccessInstructions))
            .ToList();
    }
}
