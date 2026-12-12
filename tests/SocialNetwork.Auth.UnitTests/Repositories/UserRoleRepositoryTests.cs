using SocialNetwork.Auth.Contracts.Authentication;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.Repositories.Database.Configurations;
using SocialNetwork.Auth.UnitTests.Fixture;

namespace SocialNetwork.Auth.UnitTests.Repositories;

public class UserRepositoryTests : IClassFixture<AuthDatabaseFixture>, IDisposable
{
    private const int MaxAttempts = 5;
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LockoutUntil = Now.AddMinutes(15);

    private readonly AuthDatabaseFixture _fixture;
    private readonly AuthDbContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryTests(AuthDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new UserRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetByNormalizedEmailAsync_UserExists_ReturnsUser()
    {
        // Arrange
        var user = await SeedUserAsync();
        // Act
        var result = await _repository.GetByNormalizedEmailAsync(user.NormalizedEmail);
        // Assert
        Assert.Equal(user.Id, result?.Id);
    }

    [Fact]
    public async Task GetByNormalizedEmailAsync_UserDoesNotExist_ReturnsNull()
    {
        // Arrange
        // Act
        var result = await _repository.GetByNormalizedEmailAsync("UNKNOWN@TEST.COM");
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ExistsByNormalizedEmailAsync_UserExists_ReturnsTrue()
    {
        // Arrange
        var user = await SeedUserAsync();
        // Act
        var result = await _repository.ExistsByNormalizedEmailAsync(user.NormalizedEmail);
        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsByNormalizedEmailAsync_UserDoesNotExist_ReturnsFalse()
    {
        // Arrange
        // Act
        var result = await _repository.ExistsByNormalizedEmailAsync("UNKNOWN@TEST.COM");
        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetWithRolesAsync_UserHasRole_ReturnsUserWithRoles()
    {
        // Arrange
        var user = await SeedUserAsync(roleId: RoleConfiguration.AdminRoleId);
        // Act
        var result = await _repository.GetWithRolesAsync(user.Id);
        // Assert : Include და ThenInclude-მა როლის სახელიც უნდა ჩატვირთოს
        Assert.NotNull(result);
        var userRole = Assert.Single(result.UserRoles);
        Assert.Equal(RoleNames.Admin, userRole.Role.Name);
    }

    [Fact]
    public async Task GetWithRolesAsync_UserDoesNotExist_ReturnsNull()
    {
        // Arrange
        // Act
        var result = await _repository.GetWithRolesAsync(Guid.NewGuid());
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterFailedLoginAsync_BelowMaximum_IncrementsCount()
    {
        // Arrange
        var user = await SeedUserAsync(accessFailedCount: 0);
        // Act : ExecuteUpdateAsync პირდაპირ ბაზაში წერს, SaveChanges არ სჭირდება
        await _repository.AccessFailedAsync(user.Id, MaxAttempts, LockoutUntil);
        // Assert
        var saved = await FindUserAsync(user.Id);
        Assert.Equal(1, saved?.AccessFailedCount);
        Assert.Null(saved?.LockoutEnd);
    }

    [Fact]
    public async Task RegisterFailedLoginAsync_MaximumReached_LocksAndResetsCount()
    {
        // Arrange : კიდევ ერთი არასწორი მცდელობა და ანგარიში იკეტება
        var user = await SeedUserAsync(accessFailedCount: MaxAttempts - 1);
        // Act
        await _repository.AccessFailedAsync(user.Id, MaxAttempts, LockoutUntil);
        // Assert
        var saved = await FindUserAsync(user.Id);
        Assert.Equal(0, saved?.AccessFailedCount);
        Assert.Equal(LockoutUntil, saved?.LockoutEnd);
    }

    [Fact]
    public async Task RegisterFailedLoginAsync_AnotherUser_IsNotChanged()
    {
        // Arrange
        var user = await SeedUserAsync();
        var anotherUser = await SeedUserAsync();
        // Act
        await _repository.AccessFailedAsync(user.Id, MaxAttempts, LockoutUntil);
        // Assert
        var saved = await FindUserAsync(anotherUser.Id);
        Assert.Equal(0, saved?.AccessFailedCount);
    }

    private async Task<User> SeedUserAsync(int accessFailedCount = 0, Guid? roleId = null)
    {
        var email = $"{Guid.NewGuid():N}@test.com";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = "hash",
            IsActive = true,
            AccessFailedCount = accessFailedCount
        };

        if (roleId is not null)
        {
            user.UserRoles.Add(new UserRole { Id = Guid.NewGuid(), RoleId = roleId.Value, AssignedAt = Now });
        }

        await using var context = _fixture.CreateContext();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    private async Task<User?> FindUserAsync(Guid id)
    {
        await using var context = _fixture.CreateContext();

        return await context.Users.FindAsync(id);
    }
}