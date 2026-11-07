namespace SocialNetwork.Profile.Entities;

/// <summary>უკვე დამუშავებული event-ები, რომ ერთი და იგივე შეტყობინება ორჯერ არ დამუშავდეს.</summary>
public class InboxMessage
{
    /// <summary>Auth-ის OutboxMessage.Id, რომელიც RabbitMQ-ის MessageId-ად მოდის.</summary>
    public Guid MessageId { get; set; }

    public string Type { get; set; } = null!;

    public DateTime ProcessedAt { get; set; }
}
