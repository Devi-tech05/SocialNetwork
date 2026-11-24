namespace SocialNetwork.Messaging.Api.Authentication;

public sealed record AuthenticatedUser(Guid UserId, bool IsSuperAdmin, bool MustChangePassword);
