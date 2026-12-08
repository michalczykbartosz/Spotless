using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Data;

/// <summary>
/// Wspólna baza dla wszystkich modułów.
/// Konfiguracja tabel siedzi w Data/Configurations – każdy edytuje swój plik,
/// żeby nie robić konfliktów w tym jednym.
/// </summary>
public class SpotlessDbContext(DbContextOptions<SpotlessDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Parking> Parkings => Set<Parking>();
    public DbSet<Spot> Spots => Set<Spot>();
    public DbSet<AvailabilityWindow> AvailabilityWindows => Set<AvailabilityWindow>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<AccessPoint> AccessPoints => Set<AccessPoint>();
    public DbSet<AccessPermission> AccessPermissions => Set<AccessPermission>();
    public DbSet<EntryEvent> EntryEvents => Set<EntryEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SpotlessDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder b)
    {
        // Enumy zapisujemy w bazie jako tekst – czytelniej przy podglądzie tabel.
        b.Properties<UserRole>().HaveConversion<string>();
        b.Properties<SpotType>().HaveConversion<string>();
        b.Properties<SpotStatus>().HaveConversion<string>();
        b.Properties<AvailabilityKind>().HaveConversion<string>();
        b.Properties<AvailabilitySource>().HaveConversion<string>();
        b.Properties<ReservationType>().HaveConversion<string>();
        b.Properties<ReservationStatus>().HaveConversion<string>();
        b.Properties<PaymentOperation>().HaveConversion<string>();
        b.Properties<PaymentMethod>().HaveConversion<string>();
        b.Properties<PaymentStatus>().HaveConversion<string>();
        b.Properties<PhotoStage>().HaveConversion<string>();
        b.Properties<AccessDirection>().HaveConversion<string>();
        b.Properties<PermissionStatus>().HaveConversion<string>();
        b.Properties<VehiclePresence>().HaveConversion<string>();
        b.Properties<OpenSource>().HaveConversion<string>();
        b.Properties<EntryResult>().HaveConversion<string>();
        b.Properties<IncidentType>().HaveConversion<string>();
        b.Properties<IncidentStatus>().HaveConversion<string>();
        b.Properties<IncidentResolver>().HaveConversion<string>();

        b.Properties<decimal>().HavePrecision(10, 2);
    }
}
