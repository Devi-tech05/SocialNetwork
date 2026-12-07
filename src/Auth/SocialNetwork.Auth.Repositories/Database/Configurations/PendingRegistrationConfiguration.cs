using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Auth.Entities;

namespace SocialNetwork.Auth.Repositories.Database.Configurations;

public class PendingRegistrationConfiguration : IEntityTypeConfiguration<PendingRegistration>
{
    public void Configure(EntityTypeBuilder<PendingRegistration> builder)
    {
        builder.ToTable("PendingRegistrations");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Email).HasMaxLength(256).IsRequired();
        builder.Property(p => p.NormalizedEmail).HasMaxLength(256).IsRequired();
        builder.Property(p => p.PasswordHash).HasMaxLength(256).IsUnicode(false).IsRequired();
        builder.Property(p => p.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.LastName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.CodeHash).HasMaxLength(32).IsFixedLength().IsRequired();

        builder.HasIndex(p => p.NormalizedEmail).IsUnique();
    }
}
