using System.Security.Cryptography;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Entities.Enums;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.UnitTests.Fixture;

namespace SocialNetwork.Auth.UnitTests.Repositories;

public class SessionRepositoryTests : IClassFixture<AuthDatabaseFixture>, IDisposable
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly AuthDatabaseFixture _fixture;
    private readonly AuthDbContext _context;
    private readonly SessionRepository _repository;

    public SessionRepositoryTests(AuthDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new SessionRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetByTokenHashWithUserAsync_SessionExists_ReturnsSessionWithUser()
    {
        // Arrange
        var user = await SeedUserAsync();
        var session = await SeedSessionAsync(user.Id);
        // ასლს ვაწვდით: SQL მასივს მნიშვნელობით ადარებს და არა მიმთითებლით
        var tokenHash = session.TokenHash.ToArray();
        // Act
        var result = await _repository.GetByTokenHashWithUserAsync(tokenHash);
        // Assert
        Assert.Equal(session.Id, result?.Id);
        Assert.Equal(user.Email, result?.User.Email);
    }

    [Fact]
    public async Task GetByTokenHashWithUserAsync_SessionDoesNotExist_ReturnsNull()
    {
        // Arrange
        var tokenHash = RandomNumberGenerator.GetBytes(32);
        // Act
        var result = await _repository.GetByTokenHashWithUserAsync(tokenHash);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetActiveByUserIdAsync_ActiveSession_ReturnsSession()
    {
        // Arrange
        var user = await SeedUserAsync();
        var session = await SeedSessionAsync(user.Id);
        // Act
        var result = await _repository.GetActiveByUserIdAsync(user.Id, Now);
        // Assert
        Assert.Equal(session.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task GetActiveByUserIdAsync_RevokedSession_ReturnsEmpty()
    {
        // Arrange
        var user = await SeedUserAsync();
        await SeedSessionAsync(user.Id, revokedAt: Now.AddHours(-1));
        // Act
        var result = await _repository.GetActiveByUserIdAsync(user.Id, Now);
        // Assert
        Assert.Empty(result);
    }

    [Theory]
    [InlineData(-1)] // ვადა წუთის წინ გავიდა
    [InlineData(0)]  // ვადა ზუსტად ახლა გადის: უკვე აღარ მოქმედებს
    public async Task GetActiveByUserIdAsync_ExpiredSession_ReturnsEmpty(int expiresInMinutes)
    {
        // Arrange
        var user = await SeedUserAsync();
        await SeedSessionAsync(user.Id, expiresAt: Now.AddMinutes(expiresInMinutes));
        // Act
        var result = await _repository.GetActiveByUserIdAsync(user.Id, Now);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetActiveByUserIdAsync_SessionOfAnotherUser_ReturnsEmpty()
    {
        // Arrange
        var user = await SeedUserAsync();
        var anotherUser = await SeedUserAsync();
        await SeedSessionAsync(anotherUser.Id);
        // Act
        var result = await _repository.GetActiveByUserIdAsync(user.Id, Now);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task TryRevokeAsync_ActiveSession_RevokesAndReturnsTrue()
    {
        // Arrange
        var user = await SeedUserAsync();
        var session = await SeedSessionAsync(user.Id);
        // Act
        var result = await _repository.TryRevokeAsync(session.Id, Now, SessionRevokeReason.Rotated);
        // Assert
        await using var context = _fixture.CreateContext();
        var stored = await context.Sessions.FindAsync(session.Id);
        Assert.True(result);
        Assert.Equal(Now, stored?.RevokedAt);
        Assert.Equal(SessionRevokeReason.Rotated, stored?.RevokeReason);
    }

    [Fact]
    public async Task TryRevokeAsync_AlreadyRevokedSession_ReturnsFalse()
    {
        // Arrange
        var user = await SeedUserAsync();
        var revokedAt = Now.AddHours(-1);
        var session = await SeedSessionAsync(user.Id, revokedAt: revokedAt);
        // Act
        var result = await _repository.TryRevokeAsync(session.Id, Now, SessionRevokeReason.Rotated);
        // Assert
        await using var context = _fixture.CreateContext();
        var stored = await context.Sessions.FindAsync(session.Id);
        Assert.False(result);
        Assert.Equal(revokedAt, stored?.RevokedAt);
    }

    private async Task<User> SeedUserAsync()
    {
        var email = $"{Guid.NewGuid():N}@test.com";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = "hash",
            IsActive = true
        };

        await using var context = _fixture.CreateContext();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    private async Task<Session> SeedSessionAsync(Guid userId, DateTime? expiresAt = null, DateTime? revokedAt = null)
    {
        var session = new Session
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = RandomNumberGenerator.GetBytes(32),
            ClientApp = ClientApp.Web,
            CreatedAt = Now.AddDays(-1),
            ExpiresAt = expiresAt ?? Now.AddDays(7),
            RevokedAt = revokedAt
        };

        await using var context = _fixture.CreateContext();
        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        return session;
    }
}