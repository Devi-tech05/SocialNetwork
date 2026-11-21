namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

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
        public const string Exchange = "auth.events";

        public const string UserRegistered = "user.registered";

        public const string UserDeactivated = "user.deactivated";

        public const string UserActivated = "user.activated";

        public const string UserStatusQueue = "messaging.auth.user-status";

        public const string SessionValidationQueue = "auth.session.validate";

        public const string SessionValidationRequestType = "session.validate";
    }
}
