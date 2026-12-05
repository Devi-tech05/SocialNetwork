using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Repositories.Database;
using Testcontainers.MsSql;

namespace SocialNetwork.Auth.UnitTests.Fixture
{
    public class AuthDatabaseFixture : IAsyncLifetime
    {
        private readonly MsSqlContainer _container =
            new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

        public AuthDbContext CreateContext()
        {
            var option = new DbContextOptionsBuilder<AuthDbContext>()
                .UseSqlServer(_container.GetConnectionString())
                .Options;

            return new AuthDbContext(option);
        }

        public async Task InitializeAsync()
        {
            // დაწყება
            await _container.StartAsync();
            
            // კონტექსტის შექმნა
            await using var context = CreateContext();
            
            // შემდეგ მიგრაციები, რომ რეალიური ჩვენი ბაზის მსგავს ბაზაზე ვიმუშაოთ.
            await context.Database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            await _container.DisposeAsync();
        }
    }
}
