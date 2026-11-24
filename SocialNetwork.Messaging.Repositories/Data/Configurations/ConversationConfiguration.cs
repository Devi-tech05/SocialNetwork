using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Repositories.Data.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversation", table =>
        {
            table.HasCheckConstraint("CK_Conversation_PrivatePair", "[PrivateUserLowId] < [PrivateUserHighId]");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CreatedAt).HasColumnType("datetime2");

        builder.HasIndex(c => new { c.PrivateUserLowId, c.PrivateUserHighId })
            .IsUnique()
            .HasDatabaseName("UX_Conversation_PrivatePair");

        builder.HasIndex(c => c.PrivateUserHighId)
            .HasDatabaseName("IX_Conversation_PrivateUserHigh");
    }
}
