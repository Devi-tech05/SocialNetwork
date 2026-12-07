namespace SocialNetwork.Auth.Contracts.Events.Account;

public sealed record UserEmailChangedEvent(Guid UserId, string OldEmail, string NewEmail, DateTime ChangedAt);
