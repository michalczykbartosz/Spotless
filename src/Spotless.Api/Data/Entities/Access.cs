namespace Spotless.Api.Data.Entities;

/// <summary>PUNKT_DOSTEPU – jeden przejazd z kamerą i szlabanem (Osoba 4).</summary>
public class AccessPoint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ParkingId { get; set; }
    public Parking Parking { get; set; } = null!;
    public string Name { get; set; } = null!;         // np. "Brama Północna – wjazd"
    public AccessDirection Direction { get; set; }
    public EntryMode Modes { get; set; } = EntryMode.Lpr | EntryMode.App;
}

/// <summary>UPRAWNIENIE – powstaje z opłaconej rezerwacji (WF-01).</summary>
public class AccessPermission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
    public Guid ParkingId { get; set; }               // działa na wszystkich punktach dostępu parkingu
    public string PlateNumber { get; set; } = null!;
    public DateTimeOffset EntryFrom { get; set; }     // RB-01: start - 15 min
    public DateTimeOffset EntryTo { get; set; }       // RB-01: koniec - 15 min
    public string? Pin { get; set; }
    public PermissionStatus Status { get; set; } = PermissionStatus.Active;
    public VehiclePresence Presence { get; set; } = VehiclePresence.Outside; // RB-02
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>ZDARZENIE_WJAZDU – dziennik, tylko do dopisywania (WF-04).</summary>
public class EntryEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AccessPointId { get; set; }
    public AccessPoint AccessPoint { get; set; } = null!;
    public Guid? PermissionId { get; set; }
    public string? ReadPlate { get; set; }
    public int? Confidence { get; set; }              // 0–100
    public OpenSource? Source { get; set; }
    public EntryResult Result { get; set; }
    public string? DenyReason { get; set; }           // np. NISKA_PEWNOSC, POZA_OKNEM
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
}
