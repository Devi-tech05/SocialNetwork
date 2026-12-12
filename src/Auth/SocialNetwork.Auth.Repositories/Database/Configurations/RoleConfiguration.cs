using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Auth.Contracts.Authentication;
using SocialNetwork.Auth.Entities;

namespace SocialNetwork.Auth.Repositories.Database.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public static readonly Guid UserRoleId = new("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f01");
    public static readonly Guid AdminRoleId = new("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f03");
    public static readonly Guid SuperAdminRoleId = new("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f02");

    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Name).HasMaxLength(50).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(200);

        builder.HasIndex(r => r.Name).IsUnique();

        builder.HasData(
            new Role
            {
                Id = UserRoleId,
                Name = RoleNames.User,
                Description = "Regular user",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Role
            {
                Id = SuperAdminRoleId,
                Name = RoleNames.SuperAdmin,
                Description = "Super administrator",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Role
            {
                Id = AdminRoleId,
                Name = RoleNames.Admin,
                Description = "Administrator",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            });
    }
}
