using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Infrastructure.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence.Repositories;
using SocialNetwork.Profile.UnitTests.Fixture;

namespace SocialNetwork.Profile.UnitTests.Repositories;

public class OutboxMessageRepositoryTests : IClassFixture<ProfileDatabaseFixture>, IAsyncLifetime
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly ProfileDatabaseFixture _fixture;
    private readonly ProfileDbContext _context;
    private readonly OutboxMessageRepository _repository;

    public OutboxMessageRepositoryTests(ProfileDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new OutboxMessageRepository(_context);
    }

    // ყოველი ტესტის წინ ეშვება: წინა ტესტის შეტყობინებებს ვშლით.
    public async Task InitializeAsync()
    {
        await _context.OutboxMessages.ExecuteDeleteAsync();
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
    }

    [Fact]
    public async Task GetUnprocessedAsync_ProcessedMessage_ReturnsEmpty()
    {
        // Arrange
        await SeedAsync(NewMessage(Now, processedAt: Now));
        // Act
        var result = await _repository.GetUnprocessedAsync(10);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetUnprocessedAsync_SeveralMessages_ReturnsOldestFirst()
    {
        // Arrange : განზრახ არეულად ვწერთ
        var newest = NewMessage(Now);
        var oldest = NewMessage(Now.AddHours(-2));
        var middle = NewMessage(Now.AddHours(-1));
        await SeedAsync(newest, oldest, middle);
        // Act
        var result = await _repository.GetUnprocessedAsync(10);
        // Assert
        Assert.Equal(new[] { oldest.Id, middle.Id, newest.Id }, result.Select(m => m.Id));
    }

    [Fact]
    public async Task GetUnprocessedAsync_MoreMessagesThanTake_ReturnsOldestUpToTake()
    {
        // Arrange
        var newest = NewMessage(Now);
        var oldest = NewMessage(Now.AddHours(-2));
        var middle = NewMessage(Now.AddHours(-1));
        await SeedAsync(newest, oldest, middle);
        // Act
        var result = await _repository.GetUnprocessedAsync(2);
        // Assert
        Assert.Equal(new[] { oldest.Id, middle.Id }, result.Select(m => m.Id));
    }

    private static OutboxMessage NewMessage(DateTime occurredAt, DateTime? processedAt = null)
    {
        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = "profile.updated",
            UserId = Guid.NewGuid(),
            Payload = "{}",
            OccurredAt = occurredAt,
            ProcessedAt = processedAt
        };
    }

    private async Task SeedAsync(params OutboxMessage[] messages)
    {
        await using var context = _fixture.CreateContext();
        context.OutboxMessages.AddRange(messages);
        await context.SaveChangesAsync();
    }
}