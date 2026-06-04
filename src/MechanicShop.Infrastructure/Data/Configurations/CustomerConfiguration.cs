using MechanicShop.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
                .IsRequired();

        builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

        builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

        builder.Property(c => c.Phone)
                .IsRequired()
                .HasMaxLength(15);
    }
}