namespace SocialNetwork.Auth.Contracts.Events.Lifecycle;

public sealed record UserRegisteredEvent(Guid UserId, string FirstName, string LastName, DateOnly DateOfBirth, DateTime RegisteredAt);
