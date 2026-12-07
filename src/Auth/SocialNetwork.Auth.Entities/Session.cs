using SocialNetwork.Auth.Entities.Enums;

namespace SocialNetwork.Auth.Entities;

public class Session
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public byte[] TokenHash { get; set; } = null!;

    public ClientApp ClientApp { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public SessionRevokeReason? RevokeReason { get; set; }

    public User User { get; set; } = null!;
}
