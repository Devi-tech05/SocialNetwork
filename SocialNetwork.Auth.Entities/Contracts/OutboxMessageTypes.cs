namespace SocialNetwork.Auth.Entities.Constants;

public static class OutboxMessageTypes
{
    public const string UserRegistered = "UserRegistered";
    public const string UserDeactivated = "UserDeactivated";
    public const string UserActivated = "UserActivated";
    public const string UserEmailChanged = "UserEmailChanged";
    public const string TemporaryPasswordSet = "TemporaryPasswordSet";
}