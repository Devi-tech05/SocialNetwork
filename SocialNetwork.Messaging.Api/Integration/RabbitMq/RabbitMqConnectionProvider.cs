using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class RabbitMqConnectionProvider : IAsyncDisposable
{
    private readonly ConnectionFactory _factory;
    private readonly ILogger<RabbitMqConnectionProvider> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IConnection? _connection;
    private bool _disposed;

    public RabbitMqConnectionProvider(IOptions<RabbitMqOptions> options, ILogger<RabbitMqConnectionProvider> logger)
    {
        var settings = options.Value;

        _factory = new ConnectionFactory
        {
            Uri = new Uri(settings.ConnectionString),
            ClientProvidedName = settings.ClientName,
            AutomaticRecoveryEnabled = false,
            RequestedConnectionTimeout = settings.ConnectionTimeout
        };

        _logger = logger;
    }

    public async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        var current = _connection;
        if (current is { IsOpen: true })
        {
            return current;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_connection is { IsOpen: true })
            {
                return _connection;
            }

            if (_connection is not null)
            {
                await DisposeQuietlyAsync(_connection);
                _connection = null;
            }

            _connection = await _factory.CreateConnectionAsync(cancellationToken);
            _logger.LogInformation("Connected to RabbitMQ at {Endpoint}.", _factory.Endpoint);

            return _connection;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync();
        try
        {
            _disposed = true;

            if (_connection is not null)
            {
                await DisposeQuietlyAsync(_connection);
                _connection = null;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task DisposeQuietlyAsync(IConnection connection)
    {
        try
        {
            await connection.DisposeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "The previous RabbitMQ connection could not be disposed cleanly.");
        }
    }
}
