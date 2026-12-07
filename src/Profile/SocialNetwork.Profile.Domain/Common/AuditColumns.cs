namespace SocialNetwork.Profile.Domain.Common;

public abstract class AuditColumns
{
    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
