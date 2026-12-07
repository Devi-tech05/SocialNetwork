using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Infrastructure.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence.Repositories;
using SocialNetwork.Profile.UnitTests.Fixture;

namespace SocialNetwork.Profile.UnitTests.Repositories;

public class InboxMessageRepositoryTests : IClassFixture<ProfileDatabaseFixture>, IDisposable
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly ProfileDatabaseFixture _fixture;
    private readonly ProfileDbContext _context;
    private readonly InboxMessageRepository _repository;

    public InboxMessageRepositoryTests(ProfileDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new InboxMessageRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task IsProcessedAsync_MessageExists_ReturnsTrue()
    {
        // Arrange
        var message = await SeedMessageAsync();
        // Act
        var result = await _repository.IsProcessedAsync(message.MessageId);
        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsProcessedAsync_MessageDoesNotExist_ReturnsFalse()
    {
        // Arrange
        await SeedMessageAsync();
        // Act
        var result = await _repository.IsProcessedAsync(Guid.NewGuid());
        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_SameMessageIdTwice_Throws()
    {
        // Arrange : Inbox-ის დაცვა ბაზის primary key-ზეა, ორჯერ ერთი MessageId ვერ ჩაიწერება
        var message = await SeedMessageAsync();
        var duplicate = NewMessage(message.MessageId);
        // Act
        await _repository.AddAsync(duplicate);
        var act = () => _context.SaveChangesAsync();
        // Assert
        await Assert.ThrowsAsync<DbUpdateException>(act);
    }

    private static InboxMessage NewMessage(Guid? messageId = null)
    {
        return new InboxMessage
        {
            MessageId = messageId ?? Guid.NewGuid(),
            Type = "user.registered",
            ProcessedAt = Now
        };
    }

    private async Task<InboxMessage> SeedMessageAsync()
    {
        var message = NewMessage();

        await using var context = _fixture.CreateContext();
        context.InboxMessages.Add(message);
        await context.SaveChangesAsync();

        return message;
    }
}