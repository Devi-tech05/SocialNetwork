namespace SocialNetwork.Auth.Contracts.SessionValidation;

public sealed record SessionValidationReply(
    SessionValidationStatus Status,
    Guid? UserId = null,
    IReadOnlyList<string>? Roles = null,
    DateTime? ExpiresAt = null);
