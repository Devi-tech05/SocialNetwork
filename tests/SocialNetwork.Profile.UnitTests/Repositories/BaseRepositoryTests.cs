using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Infrastructure.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence.Repositories;
using SocialNetwork.Profile.UnitTests.Fixture;

namespace SocialNetwork.Profile.UnitTests.Repositories;

// BaseRepository აბსტრაქტულია, ამიტომ UserProfileRepository-ით ვტესტავთ.
public class BaseRepositoryTests : IClassFixture<ProfileDatabaseFixture>, IDisposable
{
    private readonly ProfileDatabaseFixture _fixture;
    private readonly ProfileDbContext _context;
    private readonly UserProfileRepository _repository;

    public BaseRepositoryTests(ProfileDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new UserProfileRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetByIdAsync_EntityExists_ReturnsEntity()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        // Act
        var result = await _repository.GetByIdAsync(profile.UserId);
        // Assert
        Assert.Equal(profile.FirstName, result?.FirstName);
    }

    [Fact]
    public async Task GetByIdAsync_EntityDoesNotExist_ReturnsNull()
    {
        // Arrange
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EntitiesExist_ReturnsAll()
    {
        // Arrange : ბაზაში სხვა ტესტების პროფილებიც არის, ამიტომ რაოდენობას არ ვამოწმებთ
        var first = await SeedProfileAsync();
        var second = await SeedProfileAsync();
        // Act
        var result = await _repository.GetAllAsync();
        // Assert
        Assert.Contains(result, p => p.UserId == first.UserId);
        Assert.Contains(result, p => p.UserId == second.UserId);
    }

    [Fact]
    public async Task FindAsync_PredicateMatches_ReturnsOnlyMatching()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        await SeedProfileAsync();
        // Act
        var result = await _repository.FindAsync(p => p.FirstName == profile.FirstName);
        // Assert
        Assert.Equal(profile.UserId, Assert.Single(result).UserId); // გაერთიანებულია ორი assert.
    }

    [Fact]
    public async Task FirstOrDefaultAsync_EntityMatches_ReturnsEntity()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        // Act
        var result = await _repository.FirstOrDefaultAsync(p => p.UserId == profile.UserId);
        // Assert
        Assert.Equal(profile.FirstName, result?.FirstName);
    }

    [Fact]
    public async Task FirstOrDefaultAsync_NothingMatches_ReturnsNull()
    {
        // Arrange
        // Act
        var result = await _repository.FirstOrDefaultAsync(p => p.FirstName == "NonExisting");
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AnyAsync_EntityMatches_ReturnsTrue()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        // Act
        var result = await _repository.AnyAsync(p => p.FirstName == profile.FirstName);
        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task AnyAsync_NothingMatches_ReturnsFalse()
    {
        // Arrange
        // Act
        var result = await _repository.AnyAsync(p => p.FirstName == "NonExisting");
        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CountAsync_WithoutPredicate_CountsAll()
    {
        // Arrange : ზუსტ რიცხვს კი არა, ზრდას ვამოწმებთ
        var before = await _repository.CountAsync();
        await SeedProfileAsync();
        // Act
        var result = await _repository.CountAsync();
        // Assert
        Assert.Equal(before + 1, result);
    }

    [Fact]
    public async Task CountAsync_WithPredicate_CountsOnlyMatching()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        await SeedProfileAsync();
        // Act
        var result = await _repository.CountAsync(p => p.UserId == profile.UserId);
        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task AddAsync_ThenSaveChanges_SavesEntity()
    {
        // Arrange
        var profile = NewProfile();
        // Act
        await _repository.AddAsync(profile);
        await _context.SaveChangesAsync();
        // Assert
        Assert.NotNull(await FindProfileAsync(profile.UserId));
    }

    [Fact]
    public async Task AddRangeAsync_ThenSaveChanges_SavesEntities()
    {
        // Arrange
        var first = NewProfile();
        var second = NewProfile();
        // Act
        await _repository.AddRangeAsync([first, second]);
        await _context.SaveChangesAsync();
        // Assert
        Assert.NotNull(await FindProfileAsync(first.UserId));
        Assert.NotNull(await FindProfileAsync(second.UserId));
    }

    [Fact]
    public async Task Update_ThenSaveChanges_SavesChanges()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        profile.Description = "Updated";
        // Act
        _repository.Update(profile);
        await _context.SaveChangesAsync();
        // Assert
        var saved = await FindProfileAsync(profile.UserId);
        Assert.Equal("Updated", saved?.Description);
    }

    [Fact]
    public async Task Remove_ThenSaveChanges_DeletesEntity()
    {
        // Arrange
        var profile = await SeedProfileAsync();
        // Act
        _repository.Remove(profile);
        await _context.SaveChangesAsync();
        // Assert
        Assert.Null(await FindProfileAsync(profile.UserId));
    }

    private static UserProfile NewProfile()
    {
        return new UserProfile
        {
            UserId = Guid.NewGuid(),
            FirstName = $"Name-{Guid.NewGuid():N}",
            LastName = "Tester",
            IsActive = true
        };
    }

    private async Task<UserProfile> SeedProfileAsync()
    {
        var profile = NewProfile();

        await using var context = _fixture.CreateContext();
        context.Profiles.Add(profile);
        await context.SaveChangesAsync();

        return profile;
    }

    // ახალი context-ით ვკითხულობთ, რომ შედეგი ბაზიდან მოვიდეს და არა _context-ის მეხსიერებიდან.
    private async Task<UserProfile?> FindProfileAsync(Guid userId)
    {
        await using var context = _fixture.CreateContext();

        return await context.Profiles.FindAsync(userId);
    }
}