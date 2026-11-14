namespace SocialNetwork.Messaging.Api.Integration.RabbitMq.Contracts;

public sealed record SessionValidationRequest(string Token);

public enum SessionValidationStatus
{
    Valid = 0,
    Invalid = 1,
    MustChangePassword = 2,
    Unavailable = 3
}

public sealed record SessionValidationReply(
    SessionValidationStatus Status,
    Guid? UserId = null,
    IReadOnlyList<string>? Roles = null,
    DateTime? ExpiresAt = null);
