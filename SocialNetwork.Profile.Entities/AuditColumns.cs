namespace SocialNetwork.Profile.Entities;

public abstract class AuditColumns
{
    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
