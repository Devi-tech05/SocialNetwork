namespace SocialNetwork.Auth.Entities.Enums;

public enum SessionRevokeReason : byte
{
    Logout = 1,
    PasswordChanged = 2,
    TemporaryPasswordSet = 3,
    Deactivated = 4,
    Rotated = 5
}
