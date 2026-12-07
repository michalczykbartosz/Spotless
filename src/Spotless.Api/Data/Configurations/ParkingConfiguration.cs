using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Data.Configurations;

// Osoby 1, 2, 3: parkingi, miejsca, kalendarz
public class ParkingConfiguration : IEntityTypeConfiguration<Parking>
{
    public void Configure(EntityTypeBuilder<Parking> e)
    {
        e.Property(x => x.Location).HasColumnType("geography (point, 4326)");
        e.HasIndex(x => x.Location).HasMethod("gist");
    }
}

public class SpotConfiguration : IEntityTypeConfiguration<Spot>
{
    public void Configure(EntityTypeBuilder<Spot> e)
    {
        e.Property(x => x.Location).HasColumnType("geography (point, 4326)");
        e.HasIndex(x => x.Location).HasMethod("gist");
        e.HasOne(x => x.Parking).WithMany(p => p.Spots).HasForeignKey(x => x.ParkingId);
        e.HasOne<User>().WithMany().HasForeignKey(x => x.AssignedEmployeeId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class AvailabilityWindowConfiguration : IEntityTypeConfiguration<AvailabilityWindow>
{
    public void Configure(EntityTypeBuilder<AvailabilityWindow> e)
    {
        e.HasOne(x => x.Spot).WithMany(s => s.AvailabilityWindows).HasForeignKey(x => x.SpotId);
        e.HasIndex(x => new { x.SpotId, x.From, x.To });
    }
}
