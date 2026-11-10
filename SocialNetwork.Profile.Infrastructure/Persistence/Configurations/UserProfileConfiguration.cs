using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Profile.Domain.Entities;

namespace SocialNetwork.Profile.Infrastructure.Persistence.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("Profiles");

        builder.HasKey(p => p.UserId);
        builder.Property(p => p.UserId).ValueGeneratedNever();

        builder.Property(p => p.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.LastName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(300);
        builder.Property(p => p.AvatarUrl).HasMaxLength(500).IsUnicode(false);

        builder.OwnsOne(p => p.Location, location =>
        {
            location.Property(l => l.City).HasColumnName("City").HasMaxLength(100);
            location.Property(l => l.Country).HasColumnName("Country").HasMaxLength(100);
        });
        builder.Navigation(p => p.Location).IsRequired();

        builder.HasIndex(p => p.FirstName);
        builder.HasIndex(p => p.LastName);
    }
}
