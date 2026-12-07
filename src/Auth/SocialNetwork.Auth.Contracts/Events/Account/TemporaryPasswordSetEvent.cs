namespace SocialNetwork.Auth.Contracts.Events.Account;

public sealed record TemporaryPasswordSetEvent(Guid UserId, Guid ActorId, DateTime SetAt);
