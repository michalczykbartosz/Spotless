using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

/// <summary>Raport dla zarządcy: czy integracja ze szlabanem działa (WF-04, KPI-1).</summary>
// TODO: autoryzacja – zarządca parkingu
[ApiController]
public class AccessReportController(SpotlessDbContext db) : ControllerBase
{
    /// <summary>Udział automatycznych wjazdów na parkingu. Domyślnie ostatnie 7 dni.</summary>
    [HttpGet("/api/parkings/{parkingId:guid}/access-report")]
    public async Task<ActionResult<AccessReport>> Get(
        Guid parkingId, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to, CancellationToken ct)
    {
        if (!await db.Parkings.AnyAsync(p => p.Id == parkingId, ct))
            return NotFound(new { message = "Parking nie istnieje" });

        var toUtc = (to ?? DateTimeOffset.UtcNow).ToUniversalTime();
        var fromUtc = (from ?? toUtc.AddDays(-7)).ToUniversalTime();
        if (fromUtc >= toUtc)
            return BadRequest(new { message = "Początek okresu musi być przed końcem" });

        // Liczymy tylko bramy wjazdowe – wyjazd jest zawsze otwierany (RB-03)
        var events = await db.EntryEvents
            .Where(e => e.AccessPoint.ParkingId == parkingId
                        && e.AccessPoint.Direction == AccessDirection.Entry
                        && e.OccurredAt >= fromUtc && e.OccurredAt <= toUtc)
            .ToListAsync(ct);

        return AccessReportCalculator.Calculate(events, fromUtc, toUtc);
    }
}
