using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Repositories.Data.Configurations;

public class UserStatusReplicaConfiguration : IEntityTypeConfiguration<UserStatusReplica>
{
    public void Configure(EntityTypeBuilder<UserStatusReplica> builder)
    {
        builder.ToTable("UserStatusReplica");

        builder.HasKey(u => u.UserId);
        builder.Property(u => u.UserId).ValueGeneratedNever();

        builder.Property(u => u.StatusChangedAt).HasColumnType("datetime2");
    }
}
