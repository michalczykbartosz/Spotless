using NetTopologySuite.Geometries;

namespace Spotless.Api.Data.Entities;

/// <summary>PARKING – Osoby 2, 3.</summary>
public class Parking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public Point Location { get; set; } = null!;      // geography, SRID 4326 (lng, lat)
    public Guid? OwnerId { get; set; }                // właściciel prywatny
    public User? Owner { get; set; }
    public Guid? CompanyId { get; set; }              // albo firma
    public Company? Company { get; set; }

    public List<Spot> Spots { get; set; } = [];
    public List<AccessPoint> AccessPoints { get; set; } = [];
}

/// <summary>MIEJSCE – Osoby 2, 3, 5.</summary>
public class Spot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ParkingId { get; set; }
    public Parking Parking { get; set; } = null!;
    public string Number { get; set; } = null!;
    public string? Floor { get; set; }
    public Point Location { get; set; } = null!;
    public SpotType Type { get; set; } = SpotType.Standard;
    public decimal HourlyRate { get; set; }
    public decimal Deposit { get; set; }
    public int BufferMinutes { get; set; } = 15;
    public SpotStatus Status { get; set; } = SpotStatus.Active;
    public bool IsEmergencyPool { get; set; }         // pula awaryjna (Osoba 5)
    public Guid? AssignedEmployeeId { get; set; }     // stały przydział (Osoba 3)
    public int? MaxHeightCm { get; set; }
    public string? AccessInstructions { get; set; }   // nawigacja ostatniej mili

    public List<AvailabilityWindow> AvailabilityWindows { get; set; } = [];
}

/// <summary>OKNO_DOSTEPNOSCI – jeden kalendarz dla B2C i B2B (Osoby 1, 2, 3).</summary>
public class AvailabilityWindow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SpotId { get; set; }
    public Spot Spot { get; set; } = null!;
    public DateTimeOffset From { get; set; }
    public DateTimeOffset To { get; set; }
    public AvailabilityKind Kind { get; set; }
    public AvailabilitySource Source { get; set; }
    public string? RecurrenceRule { get; set; }       // np. RRULE z iCalendar
}

