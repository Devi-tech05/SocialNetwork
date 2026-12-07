using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.MsSql;

namespace SocialNetwork.Profile.UnitTests.Fixture
{
    public class ProfileDatabaseFixture : IAsyncLifetime
    {
        private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

        public ProfileDbContext CreateContext()
        {
            var option = new DbContextOptionsBuilder<ProfileDbContext>()
                .UseSqlServer(_container.GetConnectionString())
                .Options;

            return new ProfileDbContext(option);
        }

        public async Task InitializeAsync()
        {
            await _container.StartAsync();
            await using var context = CreateContext();
            await context.Database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            await _container.DisposeAsync();
        }
    }
}
