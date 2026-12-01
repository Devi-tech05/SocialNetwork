using Microsoft.EntityFrameworkCore;
using NSubstitute;
using SocialNetwork.Auth.Repositories.Database;

namespace SocialNetwork.Auth.UnitTests.Helpers;

internal static class DbContextMock
{
    public static AuthDbContext Create<TEntity>(DbSet<TEntity> dbSet) where TEntity : class
    {
        var context = Substitute.For<AuthDbContext>(new DbContextOptions<AuthDbContext>());
        context.Set<TEntity>().Returns(dbSet);

        return context;
    }
}