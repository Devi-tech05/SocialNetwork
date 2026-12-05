using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.UnitTests.Fixture;

namespace SocialNetwork.Auth.UnitTests.Repositories;

// BaseRepository აბსტრაქტულია, ამიტომ RoleRepository-ით ვტესტავთ.
public class BaseRepositoryTests: IClassFixture<AuthDatabaseFixture>, IDisposable
{
    private readonly AuthDatabaseFixture _fixture;
    private readonly AuthDbContext _context;
    private readonly RoleRepository _repository;

    public BaseRepositoryTests(AuthDatabaseFixture fixture)
    {
        _fixture = fixture;
        _context = _fixture.CreateContext();
        _repository = new RoleRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private async Task<Role> SeedRoleAsync()
    {
        var role = NewRole();

        await using var context = _fixture.CreateContext();
        context.Roles.Add(role);
        await context.SaveChangesAsync();

        return role;
    }

    [Fact]
    public async Task GetByIdAsync_EntityExists_ReturnsEntity()
    {
        // Arrange : ამით ცალკე context ით ჩავწერთ ბაზაში მონაცემს  // :N მხოლოდ ციფრები და ასოები, ტირეების გარეშე
        var role = await SeedRoleAsync();
        // Act : ახალი context ით ვკითხულობთ
        var result = await new RoleRepository(_context).GetByIdAsync(role.Id);
        // Assert
        Assert.Equal(role.Name, result?.Name);
    }

    [Fact]
    public async Task GetByIdAsync_EntityDoesNotExist_ReturnsNull()
    {
        // Arrange
        // Act
        var result = await new RoleRepository(_context).GetByIdAsync(Guid.NewGuid());
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EntitiesExist_ReturnsAll()
    {
        // Arrange : ბაზაში მიგრაციის და სხვა ტესტების როლებიც არის, ამიტომ რაოდენობას არ ვამოწმებთ
        var first = await SeedRoleAsync();
        var second = await SeedRoleAsync();
        // Act
        var result = await _repository.GetAllAsync();
        // Assert
        Assert.Contains(result, r => r.Id == first.Id);
        Assert.Contains(result, r => r.Id == second.Id);
    }

    [Fact]
    public async Task FindAsync_PredicateMatches_ReturnsOnlyMatching()
    {
        // Arrange
        var role1 = await SeedRoleAsync();
        await SeedRoleAsync();
        // Act
        var result = await new RoleRepository(_context).FindAsync(r => r.Id == role1.Id);
        // Assert
        Assert.Single(result);
        Assert.Equal(role1.Name, result[0].Name);
    }

    [Fact]
    public async Task FirstOrDefaultAsync_EntityMatches_ReturnsEntity()
    {
        // Arrange
        var role = await SeedRoleAsync();
        // Act
        var result = await new RoleRepository(_context).FirstOrDefaultAsync(r => r.Id == role.Id);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(role.Name, result?.Name);
    }

    [Fact]
    public async Task FirstOrDefaultAsync_NothingMatches_ReturnsNull()
    {
        // Arrange
        // Act
        var result = await new RoleRepository(_context).FirstOrDefaultAsync(r => r.Name == "NonExistingRole");
        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("Admin", true)]
    [InlineData("Unknown", false)]
    public async Task AnyAsync_Predicate_ReturnsWhetherEntityMatches(string name, bool expected)
    {
        // Arrange
        await SeedRoleAsync(); // Seed a role to ensure the database is not empty
        // Act
        var result = await new RoleRepository(_context).AnyAsync(r => r.Name == name);
        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task CountAsync_WithoutPredicate_CountsAll()
    {
        // Arrange
        var before = await _repository.CountAsync();
        await SeedRoleAsync();
        // Act
        var result = await _repository.CountAsync();
        // Assert
        Assert.Equal(before + 1, result);
    }

    [Fact]
    public async Task CountAsync_WithPredicate_CountsOnlyMatching()
    {
        // Arrange
        var role = await SeedRoleAsync();
        await SeedRoleAsync();
        // Act
        var result = await _repository.CountAsync(r => r.Id == role.Id);
        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task AddAsync_ThenSaveChanges_SavesEntity()
    {
        // Arrange
        var role = NewRole();
        // Act
        await _repository.AddAsync(role);
        await _context.SaveChangesAsync();
        // Assert
        Assert.NotNull(await FindRoleAsync(role.Id));
    }

    [Fact]
    public async Task AddRangeAsync_ThenSaveChanges_SavesEntities()
    {
        // Arrange
        var first = NewRole();
        var second = NewRole();
        // Act
        await _repository.AddRangeAsync([first, second]);
        await _context.SaveChangesAsync();
        // Assert
        Assert.NotNull(await FindRoleAsync(first.Id));
        Assert.NotNull(await FindRoleAsync(second.Id));
    }

    [Fact]
    public async Task Update_ThenSaveChanges_SavesChanges()
    {
        // Arrange
        var role = await SeedRoleAsync();
        role.Description = "Updated";
        // Act
        _repository.Update(role);
        await _context.SaveChangesAsync();
        // Assert
        var saved = await FindRoleAsync(role.Id);
        Assert.Equal("Updated", saved?.Description);
    }

    [Fact]
    public async Task Remove_ThenSaveChanges_DeletesEntity()
    {
        // Arrange
        var role = await SeedRoleAsync();
        // Act
        _repository.Remove(role);
        await _context.SaveChangesAsync();
        // Assert
        Assert.Null(await FindRoleAsync(role.Id));
    }

    private static Role NewRole()
    {
        return new Role { Id = Guid.NewGuid(), Name = $"Role-{Guid.NewGuid():N}" };
    }

    // ახალი context-ით ვკითხულობთ, რომ შედეგი ბაზიდან მოვიდეს და არა _context-ის მეხსიერებიდან.
    private async Task<Role?> FindRoleAsync(Guid id)
    {
        await using var context = _fixture.CreateContext();

        return await context.Roles.FindAsync(id);
    }
}