namespace SocialNetwork.Messaging.Repositories.RabbitMq;

public static class MessagingTopology
{
    public const string AuditRetentionQueue = "messaging.audit.retained";

    public static class SocialGraph
    {
        public const string Exchange = "social-graph.events";

        public const string FriendshipAccepted = "friendship.accepted";

        public const string FriendshipEnded = "friendship.ended";

        public const string FriendshipQueue = "messaging.social-graph.friendships";
    }

    public static class Auth
    {
        public const string UserStatusQueue = "messaging.auth.user-status";
    }
}
