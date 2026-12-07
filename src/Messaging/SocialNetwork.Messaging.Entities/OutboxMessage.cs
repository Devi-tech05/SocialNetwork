namespace SocialNetwork.Messaging.Entities;

public class OutboxMessage
{
    public const int TypeMaxLength = 200;
    public const int CorrelationIdMaxLength = 100;
    public const int LastErrorMaxLength = 2000;

    public Guid Id { get; set; }

    public string Type { get; set; } = null!;

    public string Payload { get; set; } = null!;

    public string? CorrelationId { get; set; }

    public DateTime OccurredAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int Attempts { get; set; }

    public string? LastError { get; set; }
}
