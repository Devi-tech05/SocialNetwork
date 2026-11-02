namespace SocialNetwork.Auth.Entities;

public class OutboxMessage
{
    public Guid Id { get; set; }

    public string Type { get; set; } = null!;

    public Guid UserId { get; set; }

    /// <summary>Serialized event JSON; must never contain passwords, hashes or tokens.</summary>
    public string Payload { get; set; } = null!;

    public DateTime OccurredAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int Attempts { get; set; }

    public string? LastError { get; set; }
}
