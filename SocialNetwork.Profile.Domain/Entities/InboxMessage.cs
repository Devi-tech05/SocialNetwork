namespace SocialNetwork.Profile.Domain.Entities;

public class InboxMessage
{
    public Guid MessageId { get; set; }

    public string Type { get; set; } = null!;

    public DateTime ProcessedAt { get; set; }
}
