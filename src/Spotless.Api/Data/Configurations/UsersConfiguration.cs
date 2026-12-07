using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Data.Configurations;

// Wspólne: użytkownicy, firmy, pojazdy
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> e)
    {
        e.HasIndex(x => x.Email).IsUnique();
        e.Property(x => x.Email).HasMaxLength(256);
    }
}

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> e)
    {
        e.HasIndex(x => x.TaxId).IsUnique();
    }
}

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> e)
    {
        e.Property(x => x.PlateNumber).HasMaxLength(16);
        e.HasIndex(x => x.PlateNumber);
        e.HasOne(x => x.Owner).WithMany(u => u.Vehicles).HasForeignKey(x => x.OwnerId);
    }
}
