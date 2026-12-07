using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Data.Configurations;

// Osoba 4: punkty dostępu, uprawnienia, dziennik wjazdów
public class AccessPointConfiguration : IEntityTypeConfiguration<AccessPoint>
{
    public void Configure(EntityTypeBuilder<AccessPoint> e)
    {
        e.HasOne(x => x.Parking).WithMany(p => p.AccessPoints).HasForeignKey(x => x.ParkingId);
    }
}

public class AccessPermissionConfiguration : IEntityTypeConfiguration<AccessPermission>
{
    public void Configure(EntityTypeBuilder<AccessPermission> e)
    {
        e.Property(x => x.PlateNumber).HasMaxLength(16);
        e.HasOne(x => x.Reservation).WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Cascade);
        e.HasOne<Parking>().WithMany().HasForeignKey(x => x.ParkingId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => new { x.ParkingId, x.Status, x.EntryTo });
    }
}

public class EntryEventConfiguration : IEntityTypeConfiguration<EntryEvent>
{
    public void Configure(EntityTypeBuilder<EntryEvent> e)
    {
        e.HasOne(x => x.AccessPoint).WithMany().HasForeignKey(x => x.AccessPointId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<AccessPermission>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.SetNull);
        e.HasIndex(x => new { x.AccessPointId, x.OccurredAt });
    }
}
