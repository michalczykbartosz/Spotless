using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public enum PermissionError { None, ReservationNotFound, ReservationNotPaid, InvalidPlate }

public record PermissionResult(AccessPermission? Permission, PermissionError Error)
{
    public static PermissionResult Ok(AccessPermission permission) => new(permission, PermissionError.None);
    public static PermissionResult Fail(PermissionError error) => new(null, error);
}

/// <summary>Zamiana rezerwacji na uprawnienie wjazdu na szlaban.</summary>
public class AccessPermissionService(SpotlessDbContext db)
{
    /// <summary>RB-01: wjazd od 15 min przed początkiem do 15 min przed końcem rezerwacji.</summary>
    public static readonly TimeSpan EntryMargin = TimeSpan.FromMinutes(15);

    /// <summary>
    /// Tworzy uprawnienie dla opłaconej rezerwacji. Wywołanie ponowne aktualizuje
    /// istniejące aktywne uprawnienie zamiast tworzyć drugie.
    /// </summary>
    public async Task<PermissionResult> CreateForReservationAsync(Guid reservationId, CancellationToken ct = default)
    {
        var reservation = await db.Reservations
            .Include(r => r.Vehicle)
            .Include(r => r.Spot)
            .FirstOrDefaultAsync(r => r.Id == reservationId, ct);

        if (reservation is null)
            return PermissionResult.Fail(PermissionError.ReservationNotFound);

        if (reservation.Status is not (ReservationStatus.Paid or ReservationStatus.Active))
            return PermissionResult.Fail(PermissionError.ReservationNotPaid);

        var plate = PlateNumber.Normalize(reservation.Vehicle.PlateNumber);
        if (!PlateNumber.IsValid(plate))
            return PermissionResult.Fail(PermissionError.InvalidPlate);

        var entryFrom = reservation.StartsAt.ToUniversalTime() - EntryMargin;
        var entryTo = reservation.EndsAt.ToUniversalTime() - EntryMargin;

        var permission = await db.AccessPermissions.FirstOrDefaultAsync(
            p => p.ReservationId == reservationId && p.Status == PermissionStatus.Active, ct);

        if (permission is null)
        {
            permission = new AccessPermission { ReservationId = reservationId };
            db.AccessPermissions.Add(permission);
        }

        permission.ParkingId = reservation.Spot.ParkingId;
        permission.PlateNumber = plate;
        permission.EntryFrom = entryFrom;
        permission.EntryTo = entryTo;
        permission.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);
        return PermissionResult.Ok(permission);
    }

    /// <summary>
    /// RB-06: anulowanie lub wygaśnięcie rezerwacji odwołuje uprawnienie.
    /// Status pojazdu zostaje bez zmian – wyjazd jest zawsze dozwolony (RB-03).
    /// Zwraca false, gdy rezerwacja nie ma aktywnego uprawnienia.
    /// </summary>
    public async Task<bool> RevokeForReservationAsync(Guid reservationId, CancellationToken ct = default)
    {
        var active = await db.AccessPermissions
            .Where(p => p.ReservationId == reservationId && p.Status == PermissionStatus.Active)
            .ToListAsync(ct);

        if (active.Count == 0)
            return false;

        var now = DateTimeOffset.UtcNow;
        foreach (var permission in active)
        {
            permission.Status = PermissionStatus.Revoked;
            permission.UpdatedAt = now;
        }

        await db.SaveChangesAsync(ct);
        return true;
    }
}
