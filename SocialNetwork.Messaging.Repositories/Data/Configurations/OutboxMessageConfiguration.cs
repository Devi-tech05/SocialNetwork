using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Repositories.Data.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessage", table =>
        {
            table.HasCheckConstraint("CK_OutboxMessage_Attempts", "[Attempts] >= 0");
        });

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever();

        builder.Property(m => m.Type).HasMaxLength(OutboxMessage.TypeMaxLength).IsRequired();
        builder.Property(m => m.Payload).IsRequired();
        builder.Property(m => m.CorrelationId).HasMaxLength(OutboxMessage.CorrelationIdMaxLength);
        builder.Property(m => m.LastError).HasMaxLength(OutboxMessage.LastErrorMaxLength);

        builder.Property(m => m.OccurredAt).HasColumnType("datetime2");
        builder.Property(m => m.ProcessedAt).HasColumnType("datetime2");

        builder.HasIndex(m => m.OccurredAt)
            .HasFilter("[ProcessedAt] IS NULL")
            .HasDatabaseName("IX_OutboxMessage_Pending");
    }
}
