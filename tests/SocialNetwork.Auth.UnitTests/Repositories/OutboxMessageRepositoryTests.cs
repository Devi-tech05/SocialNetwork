using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.UnitTests.Fixture;

namespace SocialNetwork.Auth.UnitTests.Repositories;

public class OutboxMessageRepositoryTests : IClassFixture<AuthDatabaseFixture>, IAsyncLifetime
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly AuthDatabaseFixture _fixture;
    private readonly AuthDbContext _context;
    private readonly OutboxMessageRepository _repository;

    public OutboxMessageRepositoryTests(AuthDatabaseFixture fixture)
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
    public async Task GetUnprocessedAsync_AttemptsBelowMaximum_ReturnsMessage()
    {
        // Arrange
        var message = NewMessage(Now, attempts: OutboxMessageRepository.MaxAttempts - 1);
        await SeedAsync(message);
        // Act
        var result = await _repository.GetUnprocessedAsync(10);
        // Assert
        Assert.Equal(message.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task GetUnprocessedAsync_MaximumAttemptsReached_ReturnsEmpty()
    {
        // Arrange
        await SeedAsync(NewMessage(Now, attempts: OutboxMessageRepository.MaxAttempts));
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

    private static OutboxMessage NewMessage(DateTime occurredAt, DateTime? processedAt = null, int attempts = 0)
    {
        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = "user.registered",
            Payload = "{}",
            OccurredAt = occurredAt,
            ProcessedAt = processedAt,
            Attempts = attempts
        };
    }

    private async Task SeedAsync(params OutboxMessage[] messages)
    {
        await using var context = _fixture.CreateContext();
        context.OutboxMessages.AddRange(messages);
        await context.SaveChangesAsync();
    }
}