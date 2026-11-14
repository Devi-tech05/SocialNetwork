namespace SocialNetwork.Messaging.Entities;

public class FriendPairReplica
{
    public Guid UserLowId { get; set; }

    public Guid UserHighId { get; set; }

    public bool IsFriend { get; set; }

    public long Version { get; set; }
}
