namespace SocialNetwork.Auth.Contracts.SessionValidation;

public enum SessionValidationStatus
{
    Valid = 0,
    Invalid = 1,
    MustChangePassword = 2,
    Unavailable = 3
}
