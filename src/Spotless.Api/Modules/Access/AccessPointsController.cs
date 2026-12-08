using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record CreateAccessPointRequest(
    Guid ParkingId,
    string Name,
    AccessDirection Direction,
    EntryMode Modes = EntryMode.Lpr | EntryMode.App);

public record AccessPointDto(Guid Id, Guid ParkingId, string Name, AccessDirection Direction, EntryMode Modes)
{
    public static AccessPointDto From(AccessPoint p) => new(p.Id, p.ParkingId, p.Name, p.Direction, p.Modes);
}

// TODO: autoryzacja (zarządca parkingu / admin)
[ApiController]
[Route("api/access-points")]
public class AccessPointsController(SpotlessDbContext db) : ControllerBase
{
    /// <summary>Dodaje bramę (punkt dostępu) do parkingu.</summary>
    [HttpPost]
    public async Task<ActionResult<AccessPointDto>> Create(CreateAccessPointRequest request)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrEmpty(name))
            return BadRequest(new { message = "Nazwa bramy jest wymagana" });

        if (!await db.Parkings.AnyAsync(p => p.Id == request.ParkingId))
            return NotFound(new { message = "Parking nie istnieje" });

        var point = new AccessPoint
        {
            ParkingId = request.ParkingId,
            Name = name,
            Direction = request.Direction,
            Modes = request.Modes
        };
        db.AccessPoints.Add(point);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = point.Id }, AccessPointDto.From(point));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccessPointDto>> GetById(Guid id)
    {
        var point = await db.AccessPoints.FindAsync(id);
        return point is null ? NotFound() : AccessPointDto.From(point);
    }

    /// <summary>Lista bram parkingu.</summary>
    [HttpGet("/api/parkings/{parkingId:guid}/access-points")]
    public async Task<ActionResult<List<AccessPointDto>>> GetForParking(Guid parkingId)
    {
        if (!await db.Parkings.AnyAsync(p => p.Id == parkingId))
            return NotFound(new { message = "Parking nie istnieje" });

        var points = await db.AccessPoints
            .Where(p => p.ParkingId == parkingId)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return points.Select(AccessPointDto.From).ToList();
    }

    /// <summary>
    /// Lista tablic dla kontrolera przy bramie (lokalna lista na 24 h).
    /// Bez changedSince: aktywne uprawnienia na najbliższe 24 h.
    /// Z changedSince: wszystko, co zmieniło się od tej chwili – także odwołane,
    /// żeby kontroler mógł je usunąć u siebie.
    /// </summary>
    // TODO: autoryzacja certyfikatem urządzenia kontrolera
    [HttpGet("{id:guid}/permissions")]
    public async Task<ActionResult<List<AccessPermissionDto>>> GetPermissions(
        Guid id, [FromQuery] DateTimeOffset? changedSince, CancellationToken ct)
    {
        var point = await db.AccessPoints.FindAsync([id], ct);
        if (point is null)
            return NotFound(new { message = "Punkt dostępu nie istnieje" });

        var query = db.AccessPermissions.Where(p => p.ParkingId == point.ParkingId);

        if (changedSince is { } since)
        {
            var sinceUtc = since.ToUniversalTime();
            query = query.Where(p => p.UpdatedAt > sinceUtc);
        }
        else
        {
            var now = DateTimeOffset.UtcNow;
            var horizon = now.AddHours(24);
            query = query.Where(p =>
                p.Status == PermissionStatus.Active &&
                p.EntryTo > now &&
                p.EntryFrom < horizon);
        }

        var permissions = await query.OrderBy(p => p.EntryFrom).ToListAsync(ct);
        return permissions.Select(AccessPermissionDto.From).ToList();
    }
}
