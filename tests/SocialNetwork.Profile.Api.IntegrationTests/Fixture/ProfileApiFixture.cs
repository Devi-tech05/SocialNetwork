using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using SocialNetwork.Profile.Api.IntegrationTests.Helpers;
using SocialNetwork.Profile.Infrastructure.Persistence;
using System.Text.Json;
using Testcontainers.MsSql;
using Testcontainers.RabbitMq;

namespace SocialNetwork.Profile.Api.IntegrationTests.Fixture;

public sealed class ProfileApiFixture : IAsyncLifetime
{
    private const string AuthEventsQueue = "profile.auth-events";

    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder("rabbitmq:4-management").Build();

    private IConnection _connection = null!;

    public WebApplicationFactory<Program> Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await Task.WhenAll(_sql.StartAsync(), _rabbitMq.StartAsync());

        //appsetting ის connection string ებს კონტეინერების მისამართით ცვლის
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:ProfileDb", _sql.GetConnectionString());
            builder.UseSetting("ConnectionStrings:rabbitmq", _rabbitMq.GetConnectionString());
        });

        //მიგრაციები ეშვება აქ, და არა startup ზე
        using (var scope = Factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ProfileDbContext>().Database.MigrateAsync();
        }

        // ერთი საერთო კავშირი ყველა ტესტისთვის
        _connection = await new ConnectionFactory
        {
            Uri = new Uri(_rabbitMq.GetConnectionString())
        }.CreateConnectionAsync();

        // ველოდებით, სანამ consumer რიგს შექმნის
        await Wait.UntilAsync(QueueExistsAsync, $"Queue '{AuthEventsQueue}'");
    }

    // messageId-ით ტესტს შეუძლია იგივე შეტყობინება ხელახლა გაგზავნოს (duplicate/inbox ტესტი)
    public async Task PublishAsync<T>(string exchange, string routingKey, T message, Guid? messageId = null)
    {
        await using var channel = await _connection.CreateChannelAsync();

        var properties = new BasicProperties
        {
            MessageId = (messageId ?? Guid.NewGuid()).ToString(),
            Type = routingKey,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };

        await channel.BasicPublishAsync(
            exchange,
            routingKey,
            mandatory: false,
            properties,
            JsonSerializer.SerializeToUtf8Bytes(message));
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await Factory.DisposeAsync();
        await Task.WhenAll(_sql.DisposeAsync().AsTask(), _rabbitMq.DisposeAsync().AsTask());
    }

    // წარუმატებელი passive declare არხს ხურავს, ამიტომ ყოველ ცდაზე ახალი არხი
    private async Task<QueueDeclareOk?> QueueExistsAsync()
    {
        await using var channel = await _connection.CreateChannelAsync();
        try
        {
            return await channel.QueueDeclarePassiveAsync(AuthEventsQueue);
        }
        catch (OperationInterruptedException)
        {
            return null;
        }
    }
}
