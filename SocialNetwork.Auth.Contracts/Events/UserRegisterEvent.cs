namespace SocialNetwork.Auth.Contracts.Events;

public record UserRegisteredEvent(Guid UserId, string FirstName, string LastName, DateTime RegisteredAt);