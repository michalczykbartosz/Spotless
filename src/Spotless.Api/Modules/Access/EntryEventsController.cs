using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record PlateReadRequest(string Plate, int Confidence, DateTimeOffset? OccurredAt);

public record EntryDecisionDto(Guid EventId, bool Open, string? Reason, string? Message, Guid? PermissionId);

public record EntryEventDto(
    Guid Id,
    string? ReadPlate,
    int? Confidence,
    OpenSource? Source,
    EntryResult Result,
    string? DenyReason,
    Guid? PermissionId,
    DateTimeOffset OccurredAt)
{
    public static EntryEventDto From(EntryEvent e) => new(
        e.Id, e.ReadPlate, e.Confidence, e.Source, e.Result, e.DenyReason, e.PermissionId, e.OccurredAt);
}

/// <summary>Odczyty z kamery przy bramie i dziennik wjazdów (WF-02, WF-04).</summary>
// TODO: autoryzacja – POST tylko kontroler bramy, GET ochrona i zarządca
[ApiController]
[Route("api/access-points/{accessPointId:guid}/events")]
public class EntryEventsController(SpotlessDbContext db, IOptions<AccessOptions> options) : ControllerBase
{
    private const int MaxEvents = 500;

    /// <summary>Kontroler zgłasza odczyt tablicy, system decyduje i zapisuje zdarzenie w dzienniku.</summary>
    [HttpPost]
    public async Task<ActionResult<EntryDecisionDto>> Report(Guid accessPointId, PlateReadRequest request, CancellationToken ct)
    {
        if (request.Confidence is < 0 or > 100)
            return BadRequest(new { message = "Pewność odczytu musi być w zakresie 0–100" });

        var point = await db.AccessPoints.FindAsync([accessPointId], ct);
        if (point is null)
            return NotFound(new { message = "Punkt dostępu nie istnieje" });

        var plate = PlateNumber.Normalize(request.Plate);
        var occurredAt = (request.OccurredAt ?? DateTimeOffset.UtcNow).ToUniversalTime();

        var permissions = await db.AccessPermissions
            .Where(p => p.ParkingId == point.ParkingId && p.PlateNumber == plate)
            .ToListAsync(ct);

        var decision = GateDecisionRules.Decide(
            point.Direction,
            new PlateRead(plate, request.Confidence, occurredAt),
            permissions,
            options.Value.PlateConfidenceThreshold);

        // RB-02: status pojazdu zmienia się przy wjeździe i wyjeździe
        if (decision.Open && decision.Permission is { } permission)
        {
            permission.Presence = point.Direction == AccessDirection.Entry
                ? VehiclePresence.Inside
                : VehiclePresence.Outside;
            permission.UpdatedAt = DateTimeOffset.UtcNow;
        }

        var entryEvent = new EntryEvent
        {
            AccessPointId = point.Id,
            PermissionId = decision.Permission?.Id,
            ReadPlate = plate,
            Confidence = request.Confidence,
            Source = decision.Open ? OpenSource.Lpr : null,
            Result = decision.Open ? EntryResult.Opened : EntryResult.Denied,
            DenyReason = decision.Reason?.ToString(),
            OccurredAt = occurredAt
        };
        db.EntryEvents.Add(entryEvent);
        await db.SaveChangesAsync(ct);

        return new EntryDecisionDto(
            entryEvent.Id, decision.Open, decision.Reason?.ToString(), decision.Message, decision.Permission?.Id);
    }

    /// <summary>Dziennik bramy, od najnowszych. Domyślnie ostatnie 24 h.</summary>
    [HttpGet]
    public async Task<ActionResult<List<EntryEventDto>>> GetLog(
        Guid accessPointId, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to, CancellationToken ct)
    {
        if (!await db.AccessPoints.AnyAsync(p => p.Id == accessPointId, ct))
            return NotFound(new { message = "Punkt dostępu nie istnieje" });

        var toUtc = (to ?? DateTimeOffset.UtcNow).ToUniversalTime();
        var fromUtc = (from ?? toUtc.AddHours(-24)).ToUniversalTime();

        var events = await db.EntryEvents
            .Where(e => e.AccessPointId == accessPointId && e.OccurredAt >= fromUtc && e.OccurredAt <= toUtc)
            .OrderByDescending(e => e.OccurredAt)
            .Take(MaxEvents)
            .ToListAsync(ct);

        return events.Select(EntryEventDto.From).ToList();
    }
}
