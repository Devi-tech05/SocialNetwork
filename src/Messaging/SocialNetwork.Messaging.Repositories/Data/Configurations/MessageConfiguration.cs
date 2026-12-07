using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Repositories.Data.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Message", table =>
        {
            table.HasCheckConstraint("CK_Message_TextNotEmpty", "LEN([Text]) > 0");
        });

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).UseIdentityColumn();

        builder.Property(m => m.Text).HasMaxLength(MessagingLimits.MessageMaxLength).IsRequired();
        builder.Property(m => m.CreatedAt).HasColumnType("datetime2");

        builder.HasOne<Conversation>()
            .WithMany()
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.ConversationId, m.CreatedAt, m.Id })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_Message_History");
    }
}
