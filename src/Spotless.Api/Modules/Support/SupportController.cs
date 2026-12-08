using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Support;

/// <summary>Osoba 5: konsola konsultanta (WF-05) i raport KPI (WF-06). Tylko konsultant / admin.</summary>
[ApiController]
[Route("api/support")]
public sealed class SupportController(SpotlessDbContext db, CurrentUser me) : SupportControllerBase
{
    /// <summary>WF-05: zgłoszenia, których automat nie rozwiązał (brak GPS, limit, brak miejsc).</summary>
    [HttpGet("incidents/open")]
    public Task<IActionResult> Open([FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () =>
        {
            if (!await me.IsStaffAsync(ct)) throw new SupportException(403, "Tylko konsultant albo admin.");
            var list = await db.Incidents.AsNoTracking()
                .Where(i => i.Status == IncidentStatus.Escalated)
                .OrderBy(i => i.CreatedAt)
                .Select(i => new
                {
                    IncidentId = i.Id,
                    i.CreatedAt,
                    i.EscalationReason,
                    i.ReservationId,
                    Driver = db.Reservations.Where(r => r.Id == i.ReservationId)
                        .Select(r => r.Driver.Email).FirstOrDefault(),
                    Parking = db.Reservations.Where(r => r.Id == i.ReservationId)
                        .Select(r => r.Spot.Parking.Name).FirstOrDefault(),
                    SpotNumber = db.Reservations.Where(r => r.Id == i.ReservationId)
                        .Select(r => r.Spot.Number).FirstOrDefault(),
                    Photo = db.Photos.Where(p => p.IncidentId == i.Id)
                        .Select(p => p.StorageUrl).FirstOrDefault(),
                })
                .ToListAsync(ct);
            return Ok(list);
        });

    /// <summary>WF-06: KPI z ostatnich N dni – R10 (rozwiązane &lt; 10 min), udział automatu, nadużycia.</summary>
    [HttpGet("kpi")]
    public Task<IActionResult> Kpi([FromQuery] int? days, [FromHeader(Name = "X-User-Id")] Guid? devUserId,
        CancellationToken ct) =>
        Handle(async () =>
        {
            if (!await me.IsStaffAsync(ct)) throw new SupportException(403, "Tylko konsultant albo admin.");
            var period = days is > 0 ? days.Value : 30;
            var since = DateTimeOffset.UtcNow.AddDays(-period);

            var rows = await db.Incidents.AsNoTracking()
                .Where(i => i.Type == IncidentType.SpotOccupied && i.CreatedAt >= since)
                .Select(i => new { i.Status, i.ResolvedBy, i.CreatedAt, i.ResolvedAt })
                .ToListAsync(ct);

            var verified = rows.Where(x => x.Status != IncidentStatus.Unjustified).ToList();
            var total = verified.Count;
            var r10 = verified.Count(x => x.Status == IncidentStatus.Resolved && x.ResolvedAt != null
                                          && x.ResolvedAt.Value - x.CreatedAt < TimeSpan.FromMinutes(10));
            var automatic = verified.Count(x => x.ResolvedBy == IncidentResolver.System);
            var unjustified = rows.Count(x => x.Status == IncidentStatus.Unjustified);

            return Ok(new
            {
                days = period,
                incidents = total,
                kpi1_r10_percent = Percent(r10, total),               // cel ≥ 90%
                kpi2_automatic_percent = Percent(automatic, total),   // cel ≥ 85%
                kpi3_unjustified_percent = Percent(unjustified, rows.Count), // cel ≤ 2%
            });
        });

    private static double Percent(int part, int all) => all == 0 ? 0 : Math.Round(100.0 * part / all, 1);
}
