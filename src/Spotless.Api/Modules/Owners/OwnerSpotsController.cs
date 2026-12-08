using Microsoft.AspNetCore.Mvc;

namespace Spotless.Api.Modules.Owners;

/// <summary>Osoba 2 (Adrian): Etap 1 – „Moje miejsca” prywatnego właściciela.</summary>
[ApiController]
[Route("api")]
public sealed class OwnerSpotsController(OwnerSpotService spots) : ControllerBase
{
    /// <summary>Dodaj miejsce razem z parkingiem (nazwa, adres, lokalizacja, numer, piętro, ustawienia).</summary>
    [HttpPost("spots")]
    [ProducesResponseType<OwnerSpotResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<IActionResult> Create([FromBody] CreateSpotRequest request,
        [FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () =>
        {
            var spot = await spots.CreateAsync(request, ct);
            return Created($"/api/spots/{spot.Id}", spot);
        });

    /// <summary>Moje miejsca (tylko z parkingów, których jestem właścicielem).</summary>
    [HttpGet("owners/me/spots")]
    [ProducesResponseType<List<OwnerSpotResponse>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Mine([FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () => Ok(await spots.GetMineAsync(ct)));

    /// <summary>Zmień ustawienia miejsca: stawka, kaucja, bufor, instrukcja dojazdu, typ, maks. wysokość.</summary>
    [HttpPut("spots/{id:guid}")]
    [ProducesResponseType<OwnerSpotResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateSpotRequest request,
        [FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) =>
        Handle(async () => Ok(await spots.UpdateAsync(id, request, ct)));

    private async Task<IActionResult> Handle(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (OwnerValidationException e)
        {
            return ValidationProblem(new ValidationProblemDetails(e.Errors));
        }
        catch (OwnersException e)
        {
            return StatusCode(e.Status, new { error = e.Message });
        }
    }
}
