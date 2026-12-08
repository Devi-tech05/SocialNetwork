using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.Profile.Api.IntegrationTests.Fixture;
using SocialNetwork.Profile.Api.IntegrationTests.Helpers;
using SocialNetwork.Profile.Contracts.Responses;
using System.Net.Http.Json;

namespace SocialNetwork.Profile.Api.IntegrationTests;

public class AuthEventsConsumerTests : IClassFixture<ProfileApiFixture>
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly ProfileApiFixture _fixture;
    private readonly HttpClient _client;

    public AuthEventsConsumerTests(ProfileApiFixture fixture)
    {
        _fixture = fixture;
        _client = _fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task UserRegistered_EventPublished_CreatesProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var @event = new UserRegisteredEvent(userId, "Nino", "Beridze", new DateOnly(2000, 5, 10), Now);
        // Act
        await _fixture.PublishAsync(AuthEvents.Exchange, AuthEvents.RoutingKeys.UserRegistered, @event);
        // Assert
        var profile = await WaitForProfileAsync(userId);
        Assert.Equal("Nino", profile.FirstName);
        Assert.Equal("Beridze", profile.LastName);
        Assert.True(profile.IsActive);
    }

    [Fact]
    public async Task UserDeactivated_EventPublished_DeactivatesProfile()
    {
        // Arrange
        var userId = await SeedRegisteredUserAsync();
        var @event = new UserDeactivatedEvent(userId, Guid.NewGuid(), null, Now);
        // Act
        await _fixture.PublishAsync(AuthEvents.Exchange, AuthEvents.RoutingKeys.UserDeactivated, @event);
        // Assert
        var profile = await WaitForProfileAsync(userId, p => !p.IsActive);
        Assert.False(profile.IsActive);
    }

    // პროფილს ველოდებით, სანამ გამოჩნდება და (თუ მოცემულია) პირობას დააკმაყოფილებს
    private Task<UserProfileResponse> WaitForProfileAsync(Guid userId, Func<UserProfileResponse, bool>? condition = null)
    {
        return Wait.UntilAsync(async () =>
        {
            var response = await _client.GetAsync($"/api/profiles/{userId}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var profile = await response.Content.ReadFromJsonAsync<UserProfileResponse>();
            return profile is not null && (condition is null || condition(profile)) ? profile : null;
        }, $"Profile '{userId}'");
    }

    // რეგისტრირებული მომხმარებელი პროფილით, სხვა ტესტების საწყისი მდგომარეობისთვის
    private async Task<Guid> SeedRegisteredUserAsync()
    {
        var userId = Guid.NewGuid();
        var @event = new UserRegisteredEvent(userId, "Nino", "Beridze", new DateOnly(2000, 5, 10), Now);

        await _fixture.PublishAsync(AuthEvents.Exchange, AuthEvents.RoutingKeys.UserRegistered, @event);
        await WaitForProfileAsync(userId);

        return userId;
    }
}
