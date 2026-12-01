using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.UnitTests.Helpers;

namespace SocialNetwork.Auth.UnitTests.Repositories;

// BaseRepository აბსტრაქტულია, ამიტომ RoleRepository-ით ვტესტავთ.
public class BaseRepositoryTests
{
    private readonly Role _user = new() { Id = Guid.NewGuid(), Name = "User" };
    private readonly Role _admin = new() { Id = Guid.NewGuid(), Name = "Admin" };
    private readonly DbSet<Role> _dbSet;
    private readonly RoleRepository _repository;

    public BaseRepositoryTests()
    {
        _dbSet = new List<Role> { _user, _admin }.BuildMockDbSet();
        _repository = new RoleRepository(DbContextMock.Create(_dbSet));
    }

    [Fact]
    public async Task GetByIdAsync_EntityExists_ReturnsEntity()
    {
        _dbSet.FindAsync(
                Arg.Is<object?[]?>(keys => keys!.Length == 1 && keys[0]!.Equals(_admin.Id)),
                Arg.Any<CancellationToken>())
            .Returns(_admin);

        var result = await _repository.GetByIdAsync(_admin.Id);

        Assert.Same(_admin, result);
    }

    [Fact]
    public async Task GetByIdAsync_EntityDoesNotExist_ReturnsNull()
    {
        _dbSet.FindAsync(Arg.Any<object?[]?>(), Arg.Any<CancellationToken>())
            .Returns((Role?)null);

        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EntitiesExist_ReturnsAll()
    {
        var result = await _repository.GetAllAsync();

        Assert.Equal([_user, _admin], result);
    }

    [Fact]
    public async Task FindAsync_PredicateMatches_ReturnsOnlyMatching()
    {
        var result = await _repository.FindAsync(r => r.Name == "Admin");

        Assert.Same(_admin, Assert.Single(result));
    }

    [Fact]
    public async Task FirstOrDefaultAsync_EntityMatches_ReturnsEntity()
    {
        var result = await _repository.FirstOrDefaultAsync(r => r.Name == "Admin");

        Assert.Same(_admin, result);
    }

    [Fact]
    public async Task FirstOrDefaultAsync_NothingMatches_ReturnsNull()
    {
        var result = await _repository.FirstOrDefaultAsync(r => r.Name == "Unknown");

        Assert.Null(result);
    }

    [Theory]
    [InlineData("Admin", true)]
    [InlineData("Unknown", false)]
    public async Task AnyAsync_Predicate_ReturnsWhetherEntityMatches(string name, bool expected)
    {
        var result = await _repository.AnyAsync(r => r.Name == name);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task CountAsync_WithoutPredicate_CountsAll()
    {
        var result = await _repository.CountAsync();

        Assert.Equal(2, result);
    }

    [Fact]
    public async Task CountAsync_WithPredicate_CountsOnlyMatching()
    {
        var result = await _repository.CountAsync(r => r.Name == "Admin");

        Assert.Equal(1, result);
    }

    [Fact]
    public async Task AddAsync_Entity_AddsToDbSet()
    {
        var role = new Role { Name = "Moderator" };

        await _repository.AddAsync(role);

        await _dbSet.Received(1).AddAsync(role, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddRangeAsync_Entities_AddsToDbSet()
    {
        Role[] roles = [new() { Name = "Moderator" }, new() { Name = "Guest" }];

        await _repository.AddRangeAsync(roles);

        await _dbSet.Received(1).AddRangeAsync(roles, Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Update_Entity_UpdatesInDbSet()
    {
        _repository.Update(_user);

        _dbSet.Received(1).Update(_user);
    }

    [Fact]
    public void Remove_Entity_RemovesFromDbSet()
    {
        _repository.Remove(_user);

        _dbSet.Received(1).Remove(_user);
    }
}