namespace SocialNetwork.Messaging.Entities;

public class Conversation
{
    public Guid Id { get; set; }

    public Guid PrivateUserLowId { get; set; }

    public Guid PrivateUserHighId { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsParticipant(Guid userId) => PrivateUserLowId == userId || PrivateUserHighId == userId;

    public Guid? GetOtherParticipant(Guid userId)
    {
        if (!IsParticipant(userId))
        {
            return null;
        }

        return PrivateUserLowId == userId ? PrivateUserHighId : PrivateUserLowId;
    }
}
