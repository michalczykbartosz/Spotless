using Microsoft.AspNetCore.Mvc;

namespace Spotless.Api.Modules.Access;

// TODO: autoryzacja
[ApiController]
[Route("api/reservations/{reservationId:guid}/access-permission")]
public class AccessPermissionsController(AccessPermissionService permissions) : ControllerBase
{
    /// <summary>
    /// Tworzy uprawnienie wjazdu dla opłaconej rezerwacji.
    /// Docelowo wywoływane automatycznie po potwierdzeniu płatności.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AccessPermissionDto>> Create(Guid reservationId, CancellationToken ct)
    {
        var result = await permissions.CreateForReservationAsync(reservationId, ct);

        return result.Error switch
        {
            PermissionError.None => AccessPermissionDto.From(result.Permission!),
            PermissionError.ReservationNotFound => NotFound(new { message = "Rezerwacja nie istnieje" }),
            PermissionError.ReservationNotPaid => Conflict(new { message = "Rezerwacja nie jest opłacona" }),
            PermissionError.InvalidPlate => BadRequest(new { message = "Nieprawidłowy numer rejestracyjny pojazdu" }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Odwołuje uprawnienie po anulowaniu rezerwacji.</summary>
    [HttpDelete]
    public async Task<IActionResult> Revoke(Guid reservationId, CancellationToken ct)
    {
        var revoked = await permissions.RevokeForReservationAsync(reservationId, ct);
        return revoked ? NoContent() : NotFound(new { message = "Brak aktywnego uprawnienia dla tej rezerwacji" });
    }

    /// <summary>
    /// Jednorazowy PIN do szlabanu – zapasowy sposób wjazdu, gdy kamera nie odczyta tablicy.
    /// Kod jest pokazywany tylko raz; ponowne wywołanie generuje nowy.
    /// </summary>
    [HttpPost("pin")]
    public async Task<ActionResult<PinResponse>> GeneratePin(Guid reservationId, CancellationToken ct)
    {
        var result = await permissions.GeneratePinAsync(reservationId, ct);
        if (result.Error != PermissionError.None)
            return NotFound(new { message = "Brak aktywnego uprawnienia dla tej rezerwacji" });

        return new PinResponse(result.Pin!, result.Permission!.EntryFrom, result.Permission.EntryTo);
    }
}

public record PinResponse(string Pin, DateTimeOffset ValidFrom, DateTimeOffset ValidTo);
