using Microsoft.EntityFrameworkCore;
using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Repositories.Data;

public class MessagingDbContext : DbContext
{
    public MessagingDbContext(DbContextOptions<MessagingDbContext> options) : base(options)
    {
    }

    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<FriendshipState> FriendshipStates => Set<FriendshipState>();

    public DbSet<UserStatus> UserStatuses => Set<UserStatus>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MessagingDbContext).Assembly);
    }
}
