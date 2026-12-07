using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Data.Configurations;

// Rezerwacje, płatności, zdjęcia, zgłoszenia
public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> e)
    {
        e.HasOne(x => x.Driver).WithMany().HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(x => x.Vehicle).WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(x => x.Spot).WithMany().HasForeignKey(x => x.SpotId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Reservation>().WithMany().HasForeignKey(x => x.OriginalReservationId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => new { x.SpotId, x.StartsAt, x.EndsAt });
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> e)
    {
        e.HasOne(x => x.Reservation).WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => x.IdempotencyKey).IsUnique();
    }
}

public class PhotoConfiguration : IEntityTypeConfiguration<Photo>
{
    public void Configure(EntityTypeBuilder<Photo> e)
    {
        e.Property(x => x.Location).HasColumnType("geography (point, 4326)");
        e.HasOne<Reservation>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Incident>().WithMany().HasForeignKey(x => x.IncidentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> e)
    {
        e.HasOne<Reservation>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Reservation>().WithMany().HasForeignKey(x => x.ReplacementReservationId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<User>().WithMany().HasForeignKey(x => x.ResolvedById).OnDelete(DeleteBehavior.SetNull);
        e.Property(x => x.Location).HasColumnType("geography (point, 4326)");
        e.HasIndex(x => new { x.Status, x.CreatedAt });
    }
}
