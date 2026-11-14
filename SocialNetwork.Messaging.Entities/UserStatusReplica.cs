namespace SocialNetwork.Messaging.Entities;

public class UserStatusReplica
{
    public Guid UserId { get; set; }

    public bool IsActive { get; set; }

    public DateTime StatusChangedAt { get; set; }
}
