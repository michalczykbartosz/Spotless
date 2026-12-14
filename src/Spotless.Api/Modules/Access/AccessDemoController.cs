using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record AccessDemoResult(
    Guid DriverId,
    Guid VehicleId,
    Guid ParkingId,
    Guid SpotId,
    Guid EntryPointId,
    Guid ExitPointId,
    Guid ReservationId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);

/// <summary>
/// Dane testowe dla modułu szlabanu – tylko w trybie Development.
/// Pozwala sprawdzić uprawnienia w Swaggerze, zanim powstaną moduły rezerwacji i płatności.
/// </summary>
[ApiController]
[Route("api/dev/access-demo")]
public class AccessDemoController(SpotlessDbContext db, IWebHostEnvironment env) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AccessDemoResult>> Create(CancellationToken ct)
    {
        if (!env.IsDevelopment())
            return NotFound();

        static Point At(double lat, double lng) => new(lng, lat) { SRID = 4326 };
        const EntryMode AllModes = EntryMode.Lpr | EntryMode.Pin | EntryMode.App;

        var driver = new User
        {
            Email = $"demo-{Guid.NewGuid():N}@spotless.test",
            Role = UserRole.Driver,
            FullName = "Kierowca Testowy"
        };
        var vehicle = new Vehicle { Owner = driver, PlateNumber = PlateNumber.Normalize("WE 4K721"), IsDefault = true };

        var parking = new Parking
        {
            Name = "Biurowiec Testowy",
            Address = "ul. Marszałkowska 100, Warszawa",
            Location = At(52.2318, 21.0110)
        };
        var spot = new Spot
        {
            Parking = parking,
            Number = "1",
            Floor = "-1",
            Location = At(52.2318, 21.0110),
            HourlyRate = 6,
            Deposit = 100
        };
        var entry = new AccessPoint { Parking = parking, Name = "Brama Północna – wjazd", Direction = AccessDirection.Entry, Modes = AllModes };
        var exit = new AccessPoint { Parking = parking, Name = "Brama Północna – wyjazd", Direction = AccessDirection.Exit, Modes = AllModes };

        // Rezerwacja od pełnej minuty za godzinę, na 4 godziny
        var now = DateTimeOffset.UtcNow;
        var startsAt = new DateTimeOffset(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0, TimeSpan.Zero).AddHours(1);
        var reservation = new Reservation
        {
            Driver = driver,
            Vehicle = vehicle,
            Spot = spot,
            StartsAt = startsAt,
            EndsAt = startsAt.AddHours(4),
            Status = ReservationStatus.Paid,
            Type = ReservationType.Rental,
            Price = 24
        };

        db.AddRange(driver, vehicle, parking, spot, entry, exit, reservation);
        await db.SaveChangesAsync(ct);

        return new AccessDemoResult(
            driver.Id, vehicle.Id, parking.Id, spot.Id, entry.Id, exit.Id,
            reservation.Id, reservation.StartsAt, reservation.EndsAt);
    }
}
