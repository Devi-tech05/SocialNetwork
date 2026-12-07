using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Auth.Entities;

namespace SocialNetwork.Auth.Repositories.Database.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.TokenHash).HasMaxLength(32).IsFixedLength().IsRequired();

        builder.HasIndex(s => s.TokenHash).IsUnique();
        builder.HasIndex(s => s.UserId).HasFilter("[RevokedAt] IS NULL");

        builder.HasOne(s => s.User)
            .WithMany(u => u.Sessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
