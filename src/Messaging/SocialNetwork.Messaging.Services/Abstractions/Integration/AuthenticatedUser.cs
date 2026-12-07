namespace SocialNetwork.Messaging.Services.Abstractions.Integration;

public sealed record AuthenticatedUser(Guid UserId, bool IsSuperAdmin, bool MustChangePassword)
{
    public const string SuperAdminRole = "SuperAdmin";
}
