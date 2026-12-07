using Microsoft.AspNetCore.Mvc;

namespace Spotless.Api.Modules.Support;

public sealed class ReportIncidentForm
{
    /// <summary>Zdjęcie zajętego miejsca (najlepiej z widoczną tablicą obcego auta).</summary>
    public IFormFile Photo { get; set; } = null!;
    /// <summary>GPS telefonu: szerokość geograficzna, np. 51.7619.</summary>
    public double? Lat { get; set; }
    /// <summary>GPS telefonu: długość geograficzna, np. 19.4579.</summary>
    public double? Lng { get; set; }
    /// <summary>Dokładność GPS w metrach.</summary>
    public double? Accuracy { get; set; }
}

public sealed record AcceptReplacementRequest(Guid SpotId);

/// <summary>Osoba 5 (Mateusz): zgłoszenie „miejsce zajęte” i miejsce zastępcze.</summary>
[ApiController]
[Route("api")]
public sealed class IncidentsController(IncidentService incidents, CurrentUser me) : SupportControllerBase
{
    /// <summary>WF-01…03: zgłoś zajęte miejsce (zdjęcie + GPS) i dostań do 3 miejsc zastępczych.</summary>
    [HttpPost("reservations/{reservationId:guid}/incidents")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public Task<IActionResult> Report(Guid reservationId, [FromForm] ReportIncidentForm form,
        [FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () => Ok(await incidents.ReportAsync(
            me.Id, reservationId, form.Photo, form.Lat, form.Lng, form.Accuracy, ct)));

    /// <summary>Odśwież propozycje miejsc zastępczych.</summary>
    [HttpGet("incidents/{incidentId:guid}/proposals")]
    public Task<IActionResult> Proposals(Guid incidentId,
        [FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () => Ok(await incidents.ProposalsAsync(me.Id, await me.IsStaffAsync(ct), incidentId, ct)));

    /// <summary>WF-04: akceptuj propozycję → darmowa rezerwacja zastępcza + zwrot za pierwotną.</summary>
    [HttpPost("incidents/{incidentId:guid}/accept")]
    public Task<IActionResult> Accept(Guid incidentId, [FromBody] AcceptReplacementRequest body,
        [FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () => Ok(await incidents.AcceptAsync(
            me.Id, await me.IsStaffAsync(ct), incidentId, body.SpotId, ct)));
}

/// <summary>Zamienia błędy biznesowe na odpowiedź { "error": "..." } z właściwym kodem HTTP.</summary>
public abstract class SupportControllerBase : ControllerBase
{
    protected async Task<IActionResult> Handle(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (SupportException e)
        {
            return StatusCode(e.Status, new { error = e.Message });
        }
    }
}
