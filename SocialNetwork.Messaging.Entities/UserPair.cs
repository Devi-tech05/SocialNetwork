using System.Data.SqlTypes;

namespace SocialNetwork.Messaging.Entities;

public readonly record struct UserPair
{
    private UserPair(Guid lowId, Guid highId)
    {
        LowId = lowId;
        HighId = highId;
    }

    public Guid LowId { get; }

    public Guid HighId { get; }

    public static UserPair Create(Guid firstUserId, Guid secondUserId)
    {
        if (firstUserId == secondUserId)
        {
            throw new ArgumentException("A pair needs two different users.");
        }

        return new SqlGuid(firstUserId).CompareTo(new SqlGuid(secondUserId)) < 0
            ? new UserPair(firstUserId, secondUserId)
            : new UserPair(secondUserId, firstUserId);
    }
}
