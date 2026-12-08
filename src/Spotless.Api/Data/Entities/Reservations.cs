using NetTopologySuite.Geometries;

namespace Spotless.Api.Data.Entities;

/// <summary>REZERWACJA – jedna tabela dla najmu, przydziału i rezerwacji zastępczej.</summary>
public class Reservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DriverId { get; set; }
    public User Driver { get; set; } = null!;
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public Guid SpotId { get; set; }
    public Spot Spot { get; set; } = null!;
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.PendingPayment;
    public ReservationType Type { get; set; } = ReservationType.Rental;
    public decimal Price { get; set; }
    public Guid? OriginalReservationId { get; set; }  // dla rezerwacji zastępczej
    public DateTimeOffset? CheckInAt { get; set; }
    public DateTimeOffset? CheckOutAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>PLATNOSC – rejestr operacji, każda operacja to osobny wiersz.</summary>
public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
    public PaymentOperation Operation { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? ProviderReference { get; set; }    // numer u operatora (Stripe/PayU)
    public string? IdempotencyKey { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>ZDJECIE – tylko do dopisywania, przechowywane ok. 30 dni.</summary>
public class Photo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReservationId { get; set; }
    public Guid? IncidentId { get; set; }             // zdjęcie dowodowe zgłoszenia (Osoba 5)
    public PhotoStage Stage { get; set; }
    public string StorageUrl { get; set; } = null!;
    public string Sha256 { get; set; } = null!;
    public DateTimeOffset TakenAt { get; set; }
    public Point? Location { get; set; }
    public bool Verified { get; set; }
}

/// <summary>ZGLOSZENIE – Osoba 5.</summary>
public class Incident
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReservationId { get; set; }
    public IncidentType Type { get; set; }
    public IncidentStatus Status { get; set; } = IncidentStatus.Open;
    public Guid? ResolvedById { get; set; }           // konsultant, jeśli rozwiązał człowiek
    public IncidentResolver? ResolvedBy { get; set; } // System albo Consultant (KPI-2)
    public Guid? ReplacementReservationId { get; set; }
    public string? Description { get; set; }
    public Point? Location { get; set; }              // GPS telefonu w chwili zgłoszenia (RB-01)
    public double? LocationAccuracyM { get; set; }
    public string? EscalationReason { get; set; }     // dlaczego trafiło do konsultanta
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ResolvedAt { get; set; }
}
