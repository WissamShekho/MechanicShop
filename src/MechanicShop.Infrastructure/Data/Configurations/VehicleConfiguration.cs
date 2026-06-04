using MechanicShop.Domain.Entities.Customers.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.CustomerId)
                .IsRequired();

                builder.Property(v => v.LicensePlate).IsRequired().HasMaxLength(10);

                builder.Property(v => v.Make).IsRequired().HasMaxLength(30);

                builder.Property(v => v.Model).IsRequired().HasMaxLength(30);

                builder.Property(v => v.Year).IsRequired();

                // makes sure the min value of 'year' is 1950
                builder.ToTable(v => v.HasCheckConstraint("CK_Min_Year", "[Year] >= 1950"));
    }
}