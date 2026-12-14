using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record OpenGateRequest(Guid AccessPointId, double Lat, double Lng, DateTimeOffset? OccurredAt);

/// <summary>
/// Przycisk „Otwórz szlaban” w aplikacji kierowcy (WF-03) – zapasowy kanał,
/// gdy kamera nie odczyta tablicy.
/// </summary>
// TODO: autoryzacja – tylko kierowca, do którego należy rezerwacja
[ApiController]
public class AppGateController(SpotlessDbContext db, IOptions<AccessOptions> options) : ControllerBase
{
    /// <summary>RB-05: telefon maksymalnie 50 m od bramy.</summary>
    public const double MaxDistanceMeters = 50;

    [HttpPost("/api/reservations/{reservationId:guid}/open-gate")]
    public async Task<ActionResult<EntryDecisionDto>> Open(Guid reservationId, OpenGateRequest request, CancellationToken ct)
    {
        if (request.Lat is < -90 or > 90 || request.Lng is < -180 or > 180)
            return BadRequest(new { message = "Nieprawidłowa lokalizacja" });

        var point = await db.AccessPoints
            .Include(p => p.Parking)
            .FirstOrDefaultAsync(p => p.Id == request.AccessPointId, ct);
        if (point is null)
            return NotFound(new { message = "Punkt dostępu nie istnieje" });

        if (!point.Modes.HasFlag(EntryMode.App))
            return BadRequest(new { message = "Ta brama nie obsługuje otwierania z aplikacji" });

        var permission = await db.AccessPermissions.FirstOrDefaultAsync(p =>
            p.ReservationId == reservationId
            && p.ParkingId == point.ParkingId
            && p.Status == PermissionStatus.Active, ct);
        if (permission is null)
            return NotFound(new { message = "Brak aktywnego uprawnienia na tym parkingu" });

        var occurredAt = (request.OccurredAt ?? DateTimeOffset.UtcNow).ToUniversalTime();

        // Brama nie ma własnej lokalizacji w modelu – liczymy od punktu parkingu
        var location = point.Parking.Location;
        var distance = GeoDistance.Meters(request.Lat, request.Lng, location.Y, location.X);

        var decision = distance > MaxDistanceMeters
            ? GateDecision.Deny(DenyReason.TooFar,
                $"Jesteś {Math.Round(distance)} m od bramy. Podjedź bliżej (maks. {MaxDistanceMeters:0} m).", permission)
            : GateDecisionRules.Decide(
                point.Direction,
                new PlateRead(permission.PlateNumber, 100, occurredAt),
                [permission],
                options.Value.PlateConfidenceThreshold);

        if (decision.Open)
        {
            permission.Presence = point.Direction == AccessDirection.Entry
                ? VehiclePresence.Inside
                : VehiclePresence.Outside;
            permission.UpdatedAt = DateTimeOffset.UtcNow;
        }

        var entryEvent = new EntryEvent
        {
            AccessPointId = point.Id,
            PermissionId = permission.Id,
            ReadPlate = permission.PlateNumber,
            Source = decision.Open ? OpenSource.App : null,
            Result = decision.Open ? EntryResult.Opened : EntryResult.Denied,
            DenyReason = decision.Reason?.ToString(),
            OccurredAt = occurredAt
        };
        db.EntryEvents.Add(entryEvent);
        await db.SaveChangesAsync(ct);

        return new EntryDecisionDto(
            entryEvent.Id, decision.Open, decision.Reason?.ToString(), decision.Message, permission.Id);
    }
}
