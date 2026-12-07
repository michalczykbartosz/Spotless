namespace Spotless.Api.Data.Entities;

/// <summary>UZYTKOWNIK – wspólne dla wszystkich.</summary>
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = null!;
    public UserRole Role { get; set; } = UserRole.Driver;
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? TaxId { get; set; }      // NIP (DAC7)
    public string? Address { get; set; }    // adres (DAC7)
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<Vehicle> Vehicles { get; set; } = [];
}

/// <summary>FIRMA – Osoba 3.</summary>
public class Company
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public string TaxId { get; set; } = null!;
    public string? Subscription { get; set; }
}

/// <summary>POJAZD – Osoby 1, 4, 5.</summary>
public class Vehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public string PlateNumber { get; set; } = null!;   // zapisujemy bez spacji, wielkie litery
    public int? HeightCm { get; set; }
    public bool IsDefault { get; set; }
}
