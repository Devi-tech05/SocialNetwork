using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SocialNetwork.Messaging.Repositories.Data;

public class DesignTimeMessagingDbContextFactory : IDesignTimeDbContextFactory<MessagingDbContext>
{
    private const string DefaultConnection =
        "Server=(localdb)\\MSSQLLocalDB;Database=MessagingDb;Trusted_Connection=True;TrustServerCertificate=True";

    public MessagingDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("MESSAGING_DB_CONNECTION") ?? DefaultConnection;

        var options = new DbContextOptionsBuilder<MessagingDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new MessagingDbContext(options);
    }
}
