using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record PinEntryRequest(string Pin, DateTimeOffset? OccurredAt);

/// <summary>Wjazd na jednorazowy PIN wpisany na klawiaturze przy bramie.</summary>
// TODO: autoryzacja – tylko kontroler bramy
[ApiController]
[Route("api/access-points/{accessPointId:guid}/pin")]
public class PinEntryController(SpotlessDbContext db, IOptions<AccessOptions> options) : ControllerBase
{
    private const string InvalidPinReason = "InvalidPin";
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan AttemptWindow = TimeSpan.FromMinutes(5);

    [HttpPost]
    public async Task<ActionResult<EntryDecisionDto>> Enter(Guid accessPointId, PinEntryRequest request, CancellationToken ct)
    {
        var point = await db.AccessPoints.FindAsync([accessPointId], ct);
        if (point is null)
            return NotFound(new { message = "Punkt dostępu nie istnieje" });

        if (!point.Modes.HasFlag(EntryMode.Pin))
            return BadRequest(new { message = "Ta brama nie obsługuje wjazdu na PIN" });

        if (!PinCode.IsWellFormed(request.Pin))
            return BadRequest(new { message = $"PIN musi mieć {PinCode.Length} cyfr" });

        // Ochrona przed zgadywaniem kodów
        var now = DateTimeOffset.UtcNow;
        var since = now - AttemptWindow;
        var failedAttempts = await db.EntryEvents.CountAsync(e =>
            e.AccessPointId == point.Id && e.DenyReason == InvalidPinReason && e.OccurredAt >= since, ct);
        if (failedAttempts >= MaxFailedAttempts)
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { message = "Za dużo błędnych prób. Spróbuj ponownie za kilka minut." });

        var pinHash = PinCode.Hash(request.Pin);
        var permission = await db.AccessPermissions.FirstOrDefaultAsync(p =>
            p.ParkingId == point.ParkingId && p.Status == PermissionStatus.Active && p.Pin == pinHash, ct);

        if (permission is null)
        {
            // Czas serwera, żeby nie dało się obejść limitu podając starą datę
            var denied = new EntryEvent
            {
                AccessPointId = point.Id,
                Result = EntryResult.Denied,
                DenyReason = InvalidPinReason,
                OccurredAt = now
            };
            db.EntryEvents.Add(denied);
            await db.SaveChangesAsync(ct);
            return new EntryDecisionDto(denied.Id, false, InvalidPinReason, "Nieprawidłowy PIN.", null);
        }

        var occurredAt = (request.OccurredAt ?? now).ToUniversalTime();

        // PIN zastępuje odczyt kamery – reszta reguł (okno wjazdu, jeden wjazd naraz) bez zmian
        var decision = GateDecisionRules.Decide(
            point.Direction,
            new PlateRead(permission.PlateNumber, 100, occurredAt),
            [permission],
            options.Value.PlateConfidenceThreshold);

        if (decision.Open)
        {
            permission.Presence = point.Direction == AccessDirection.Entry
                ? VehiclePresence.Inside
                : VehiclePresence.Outside;
            permission.Pin = null; // kod jednorazowy
            permission.UpdatedAt = DateTimeOffset.UtcNow;
        }

        var entryEvent = new EntryEvent
        {
            AccessPointId = point.Id,
            PermissionId = permission.Id,
            ReadPlate = permission.PlateNumber,
            Source = decision.Open ? OpenSource.Pin : null,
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
