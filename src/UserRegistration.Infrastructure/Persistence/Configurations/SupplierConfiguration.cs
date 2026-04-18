using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Persistence.Configurations;

public sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");
        builder.HasKey(supplier => supplier.Id);

        builder.Property(supplier => supplier.Id).HasColumnName("id");
        builder.Property(supplier => supplier.CompanyName).HasColumnName("company_name").HasMaxLength(180).IsRequired();
        builder.Property(supplier => supplier.ContactName).HasColumnName("contact_name").HasMaxLength(120).IsRequired();
        builder.Property(supplier => supplier.Email).HasColumnName("email").HasMaxLength(320).IsRequired();
        builder.Property(supplier => supplier.Phone).HasColumnName("phone").HasMaxLength(40).IsRequired();
        builder.Property(supplier => supplier.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(supplier => supplier.Email).IsUnique();
    }
}
