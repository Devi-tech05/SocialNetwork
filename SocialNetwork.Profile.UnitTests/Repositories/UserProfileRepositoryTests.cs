using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Infrastructure.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence.Repositories;
using SocialNetwork.Profile.UnitTests.Fixture;

namespace SocialNetwork.Profile.UnitTests.Repositories;

public class UserProfileRepositoryTests : IClassFixture<ProfileDatabaseFixture>, IAsyncLifetime
{
    private readonly ProfileDatabaseFixture _fixture;
    private readonly ProfileDbContext _context;
    private readonly UserProfileRepository _repository;

    private readonly UserProfile _ninoBeridze = CreateProfile("Nino", "Beridze");
    private readonly UserProfile _anaBeridze = CreateProfile("Ana", "Beridze");
    private readonly UserProfile _anaAbashidze = CreateProfile("Ana", "Abashidze");
    private readonly UserProfile _inactive = CreateProfile("Luka", "Beridze", isActive: false);

    public UserProfileRepositoryTests(ProfileDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new UserProfileRepository(_context);
    }

    // ყოველი ტესტის წინ: ცხრილს ვასუფთავებთ და ერთსა და იმავე ოთხ პროფილს ვწერთ.
    public async Task InitializeAsync()
    {
        await _context.Profiles.ExecuteDeleteAsync();
        await SeedAsync(_ninoBeridze, _anaBeridze, _anaAbashidze, _inactive);
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
    }

    [Fact]
    public async Task SearchActiveAsync_TermMatchesFirstName_ReturnsProfile()
    {
        // Arrange
        // Act
        var result = await _repository.SearchActiveAsync("Nin", skip: 0, take: 10);
        // Assert
        Assert.Equal(_ninoBeridze.UserId, Assert.Single(result).UserId);
    }

    [Fact]
    public async Task SearchActiveAsync_TermMatchesLastName_ReturnsProfile()
    {
        // Arrange
        // Act
        var result = await _repository.SearchActiveAsync("Abash", skip: 0, take: 10);
        // Assert
        Assert.Equal(_anaAbashidze.UserId, Assert.Single(result).UserId);
    }

    [Fact]
    public async Task SearchActiveAsync_DifferentCase_ReturnsProfile()
    {
        // Arrange : SQL Server დიდ და პატარა ასოს არ არჩევს
        // Act
        var result = await _repository.SearchActiveAsync("nino", skip: 0, take: 10);
        // Assert
        Assert.Equal(_ninoBeridze.UserId, Assert.Single(result).UserId);
    }

    [Fact]
    public async Task SearchActiveAsync_InactiveProfile_ReturnsEmpty()
    {
        // Arrange
        // Act
        var result = await _repository.SearchActiveAsync("Luka", skip: 0, take: 10);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchActiveAsync_NothingMatches_ReturnsEmpty()
    {
        // Arrange
        // Act
        var result = await _repository.SearchActiveAsync("Unknown", skip: 0, take: 10);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchActiveAsync_SeveralMatches_OrdersByFirstNameThenLastName()
    {
        // Arrange
        // Act
        var result = await _repository.SearchActiveAsync("dze", skip: 0, take: 10);
        // Assert
        Assert.Equal(
            new[] { _anaAbashidze.UserId, _anaBeridze.UserId, _ninoBeridze.UserId },
            result.Select(p => p.UserId));
    }

    [Fact]
    public async Task SearchActiveAsync_SameNames_OrdersByUserId()
    {
        // Arrange
        var first = CreateProfile("Saba", "Tsiklauri", userId: new Guid("00000000-0000-0000-0000-000000000001"));
        var second = CreateProfile("Saba", "Tsiklauri", userId: new Guid("00000000-0000-0000-0000-000000000002"));
        await SeedAsync(second, first);
        // Act
        var result = await _repository.SearchActiveAsync("Saba", skip: 0, take: 10);
        // Assert
        Assert.Equal(new[] { first.UserId, second.UserId }, result.Select(p => p.UserId));
    }

    [Fact]
    public async Task SearchActiveAsync_SkipAndTake_ReturnsRequestedPage()
    {
        // Arrange
        // Act
        var result = await _repository.SearchActiveAsync("dze", skip: 1, take: 1);
        // Assert
        Assert.Equal(_anaBeridze.UserId, Assert.Single(result).UserId);
    }

    [Theory]
    [InlineData("dze", 3)]
    [InlineData("Nino", 1)]
    [InlineData("Luka", 0)]
    public async Task CountActiveAsync_Term_CountsOnlyActiveMatches(string term, int expected)
    {
        // Arrange
        // Act
        var result = await _repository.CountActiveAsync(term);
        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task SearchAllAsync_WithoutFilters_ReturnsAllOrdered(string? term)
    {
        // Arrange
        // Act
        var result = await _repository.SearchAllAsync(term, isActive: null, skip: 0, take: 10);
        // Assert
        Assert.Equal(
            new[] { _anaAbashidze.UserId, _anaBeridze.UserId, _inactive.UserId, _ninoBeridze.UserId },
            result.Select(p => p.UserId));
    }

    [Fact]
    public async Task SearchAllAsync_ActiveOnly_ReturnsActiveProfiles()
    {
        // Arrange
        // Act
        var result = await _repository.SearchAllAsync(term: null, isActive: true, skip: 0, take: 10);
        // Assert
        Assert.Equal(
            new[] { _anaAbashidze.UserId, _anaBeridze.UserId, _ninoBeridze.UserId },
            result.Select(p => p.UserId));
    }

    [Fact]
    public async Task SearchAllAsync_InactiveOnly_ReturnsInactiveProfiles()
    {
        // Arrange
        // Act
        var result = await _repository.SearchAllAsync(term: null, isActive: false, skip: 0, take: 10);
        // Assert
        Assert.Equal(_inactive.UserId, Assert.Single(result).UserId);
    }

    [Fact]
    public async Task SearchAllAsync_TermAndIsActive_AppliesBothFilters()
    {
        // Arrange
        // Act
        var result = await _repository.SearchAllAsync("Beridze", isActive: true, skip: 0, take: 10);
        // Assert
        Assert.Equal(new[] { _anaBeridze.UserId, _ninoBeridze.UserId }, result.Select(p => p.UserId));
    }

    [Fact]
    public async Task SearchAllAsync_SkipAndTake_ReturnsRequestedPage()
    {
        // Arrange
        // Act
        var result = await _repository.SearchAllAsync(term: null, isActive: null, skip: 1, take: 2);
        // Assert
        Assert.Equal(new[] { _anaBeridze.UserId, _inactive.UserId }, result.Select(p => p.UserId));
    }

    [Theory]
    [InlineData(null, null, 4)]
    [InlineData(null, true, 3)]
    [InlineData(null, false, 1)]
    [InlineData("Beridze", null, 3)]
    [InlineData("Beridze", true, 2)]
    [InlineData("Unknown", null, 0)]
    public async Task CountAllAsync_Filters_CountsMatching(string? term, bool? isActive, int expected)
    {
        // Arrange
        // Act
        var result = await _repository.CountAllAsync(term, isActive);
        // Assert
        Assert.Equal(expected, result);
    }

    private static UserProfile CreateProfile(string firstName, string lastName, bool isActive = true, Guid? userId = null)
    {
        return new UserProfile
        {
            UserId = userId ?? Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            IsActive = isActive
        };
    }

    private async Task SeedAsync(params UserProfile[] profiles)
    {
        await using var context = _fixture.CreateContext();
        context.Profiles.AddRange(profiles);
        await context.SaveChangesAsync();
    }
}