namespace SocialNetwork.Auth.Contracts.Events;

// RabbitMQ-ის საჯარო კონტრაქტი: Auth აქ აქვეყნებს, consumer-ები ამ key-ებზე აკეთებენ bind-ს.
public static class AuthEvents
{
    public const string Exchange = "auth.events";

    public static class RoutingKeys
    {
        public const string UserRegistered = "user.registered";
        public const string UserDeactivated = "user.deactivated";
        public const string UserActivated = "user.activated";
        public const string UserEmailChanged = "user.email-changed";
        public const string TemporaryPasswordSet = "user.temporary-password-set";
    }
}
