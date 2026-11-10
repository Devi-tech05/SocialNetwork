namespace SocialNetwork.Profile.Domain.Entities;

public class OutboxMessage
{
    public Guid Id { get; set; }

    // RabbitMQ-ს routing key, მაგალითად "profile.updated".
    public string Type { get; set; } = null!;

    public Guid UserId { get; set; }

    public string Payload { get; set; } = null!;

    public DateTime OccurredAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int Attempts { get; set; }

    public string? LastError { get; set; }
}
