using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Persistence.Configurations;

public sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");
        builder.HasKey(client => client.Id);

        builder.Property(client => client.Id).HasColumnName("id");
        builder.Property(client => client.FirstName).HasColumnName("first_name").HasMaxLength(120).IsRequired();
        builder.Property(client => client.LastName).HasColumnName("last_name").HasMaxLength(120).IsRequired();
        builder.Property(client => client.Email).HasColumnName("email").HasMaxLength(320).IsRequired();
        builder.Property(client => client.Phone).HasColumnName("phone").HasMaxLength(40).IsRequired();
        builder.Property(client => client.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(client => client.Email).IsUnique();
    }
}
