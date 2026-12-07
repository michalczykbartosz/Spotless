using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Support;

/// <summary>
/// TYLKO tryb Development: dane testowe (parkingi w centrum Łodzi) i szybkie tworzenie rezerwacji,
/// żeby dało się przeklikać moduł w Swaggerze. Na produkcji te endpointy zwracają 404.
/// </summary>
[ApiController]
[Route("api/dev")]
public sealed class DevSeedController(SpotlessDbContext db, IWebHostEnvironment env) : ControllerBase
{
    public static readonly Guid DriverId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid ConsultantId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private const string DemoPrefix = "[DEMO] ";

    /// <summary>Tworzy kierowcę, konsultanta, firmę i 5 parkingów (14 miejsc, w tym 3 w puli awaryjnej).</summary>
    [HttpPost("seed")]
    public async Task<IActionResult> Seed(CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();
        if (await db.Parkings.AnyAsync(p => p.Name.StartsWith(DemoPrefix), ct))
            return Ok(new { message = "Dane demo już są.", driverId = DriverId, consultantId = ConsultantId });

        var company = new Company { Name = DemoPrefix + "Biurowiec Piotrkowska", TaxId = "DEMO0000001" };
        db.Companies.Add(company);
        db.Users.Add(new User { Id = DriverId, Email = "kierowca@demo.pl", Role = UserRole.Driver, FullName = "Ewa (demo)" });
        db.Users.Add(new User { Id = ConsultantId, Email = "konsultant@demo.pl", Role = UserRole.Consultant, FullName = "Magda (demo)" });
        db.Vehicles.Add(new Vehicle { OwnerId = DriverId, PlateNumber = "EL12345", IsDefault = true });

        // nazwa, adres, lat, lng, ile miejsc, stawka, kaucja, ile w puli awaryjnej, instrukcja
        (string Name, string Address, double Lat, double Lng, int Count, decimal Rate, decimal Deposit, int Emergency, string Info)[] data =
        [
            ("Biurowiec Piotrkowska", "ul. Piotrkowska 148, Łódź", 51.7618, 19.4578, 4, 6.00m, 50m, 2, "Wjazd od ul. Roosevelta, poziom -1"),
            ("Hotel Centrum", "ul. Kilińskiego 59, Łódź", 51.7645, 19.4625, 3, 7.50m, 0m, 1, "Brama obok recepcji, miejsca 10–12"),
            ("Uczelnia", "ul. Wólczańska 215, Łódź", 51.7520, 19.4530, 3, 4.00m, 0m, 0, "Wjazd od ul. Stefanowskiego"),
            ("Manufaktura Biuro", "ul. Ogrodowa 17, Łódź", 51.7795, 19.4485, 2, 5.00m, 0m, 0, "Szlaban przy budynku B"),
            ("Plac Wolności", "Plac Wolności 2, Łódź", 51.7770, 19.4545, 2, 8.00m, 100m, 0, "Podwórko, kod do bramy w aplikacji"),
        ];

        var now = DateTimeOffset.UtcNow;
        foreach (var d in data)
        {
            var point = new Point(d.Lng, d.Lat) { SRID = 4326 }; // najpierw długość!
            var parking = new Parking { Name = DemoPrefix + d.Name, Address = d.Address, Location = point, CompanyId = company.Id };
            db.Parkings.Add(parking);
            db.AccessPoints.Add(new AccessPoint { ParkingId = parking.Id, Name = "Brama główna", Direction = AccessDirection.Entry });

            for (var i = 1; i <= d.Count; i++)
            {
                var spot = new Spot
                {
                    ParkingId = parking.Id,
                    Number = i.ToString(),
                    Location = new Point(d.Lng, d.Lat) { SRID = 4326 },
                    Type = i == 1 ? SpotType.EvCharging : SpotType.Standard,
                    HourlyRate = d.Rate,
                    Deposit = d.Deposit,
                    BufferMinutes = 15,
                    IsEmergencyPool = i > d.Count - d.Emergency,
                    AccessInstructions = d.Info,
                };
                db.Spots.Add(spot);
                db.AvailabilityWindows.Add(new AvailabilityWindow
                {
                    SpotId = spot.Id,
                    From = now.AddDays(-1),
                    To = now.AddDays(90),
                    Kind = AvailabilityKind.Available,
                    Source = AvailabilitySource.CompanyRule,
                    RecurrenceRule = "demo: cała doba",
                });
            }
        }
        await db.SaveChangesAsync(ct);
        return Ok(new { message = "Dodano dane demo.", driverId = DriverId, consultantId = ConsultantId });
    }

    /// <summary>Opłacona rezerwacja kierowcy demo: od teraz na 2 h, na najbliższym wolnym miejscu z puli ogólnej.</summary>
    [HttpPost("reservation")]
    public async Task<IActionResult> CreateReservation(CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();
        var now = DateTimeOffset.UtcNow;
        var end = now.AddHours(2);

        var vehicleId = await db.Vehicles.Where(v => v.OwnerId == DriverId).Select(v => v.Id).FirstOrDefaultAsync(ct);
        if (vehicleId == Guid.Empty) return BadRequest(new { error = "Najpierw POST /api/dev/seed" });

        var spot = await db.Spots
            .Include(s => s.Parking)
            .Where(s => s.Status == SpotStatus.Active && !s.IsEmergencyPool && s.Parking.Name.StartsWith(DemoPrefix)
                        && !db.Reservations.Any(r => r.SpotId == s.Id && r.StartsAt < end && r.EndsAt > now
                            && (r.Status == ReservationStatus.Paid || r.Status == ReservationStatus.Active
                                || r.Status == ReservationStatus.PendingPayment)))
            .OrderBy(s => s.Parking.Name).ThenBy(s => s.Number)
            .FirstOrDefaultAsync(ct);
        if (spot is null) return BadRequest(new { error = "Brak wolnych miejsc demo. Zrób POST /api/dev/reset" });

        var price = 2 * spot.HourlyRate + 2m;
        var reservation = new Reservation
        {
            DriverId = DriverId, VehicleId = vehicleId, SpotId = spot.Id,
            StartsAt = now, EndsAt = end, Status = ReservationStatus.Paid, Type = ReservationType.Rental, Price = price,
        };
        db.Reservations.Add(reservation);
        db.Payments.Add(new Payment
        {
            ReservationId = reservation.Id, Operation = PaymentOperation.Charge, Amount = price,
            Method = PaymentMethod.Blik, Status = PaymentStatus.Succeeded,
            IdempotencyKey = $"demo-charge-{reservation.Id}",
        });
        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            reservationId = reservation.Id,
            parking = spot.Parking.Name,
            spot = spot.Number,
            price,
            // te współrzędne wpisz jako lat/lng w zgłoszeniu, żeby przejść regułę „≤ 100 m”
            lat = spot.Location.Y,
            lng = spot.Location.X,
        });
    }

    /// <summary>Przywraca zawieszone miejsca demo i anuluje rezerwacje kierowcy demo – żeby testować od nowa.</summary>
    [HttpPost("reset")]
    public async Task<IActionResult> Reset(CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();
        var spots = await db.Spots.Where(s => s.Parking.Name.StartsWith(DemoPrefix) && s.Status != SpotStatus.Active)
            .ToListAsync(ct);
        spots.ForEach(s => s.Status = SpotStatus.Active);
        var reservations = await db.Reservations.Where(r => r.DriverId == DriverId
                && (r.Status == ReservationStatus.Paid || r.Status == ReservationStatus.Active))
            .ToListAsync(ct);
        reservations.ForEach(r => r.Status = ReservationStatus.Cancelled);
        await db.SaveChangesAsync(ct);
        return Ok(new { reactivatedSpots = spots.Count, cancelledReservations = reservations.Count });
    }
}
