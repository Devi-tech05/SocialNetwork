using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Repositories.Data.Configurations;

public class FriendPairReplicaConfiguration : IEntityTypeConfiguration<FriendPairReplica>
{
    public void Configure(EntityTypeBuilder<FriendPairReplica> builder)
    {
        builder.ToTable("FriendPairReplica", table =>
        {
            table.HasCheckConstraint("CK_FriendPairReplica_Order", "[UserLowId] < [UserHighId]");
            table.HasCheckConstraint("CK_FriendPairReplica_Version", "[Version] >= 0");
        });

        builder.HasKey(f => new { f.UserLowId, f.UserHighId });

        builder.HasIndex(f => f.UserHighId).HasDatabaseName("IX_FriendPairReplica_High");
    }
}
