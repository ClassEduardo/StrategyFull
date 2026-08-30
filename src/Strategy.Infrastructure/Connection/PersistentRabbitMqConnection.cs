using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Strategy.Infrastructure.Config;
using Strategy.Infrastructure.Interfaces;

namespace Strategy.Infrastructure.Connection;

public class PersistentRabbitMqConnection(
    IOptions<RabbitMqSettings> options
) : IRabbitMqConnection
{
    private readonly RabbitMqSettings _settings = options.Value;

    private IConnection? _connection;
    private bool _disposed;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public bool IsConnected => _connection?.IsOpen == true && !_disposed;

    public IConnection Connection =>
        _connection ?? throw new InvalidOperationException("No RabbitMQ connections are available.");

    public async Task ConnectAsync(CancellationToken ct = default)
    {
        if (IsConnected) return;

        await _lock.WaitAsync(ct);

        try
        {
            if (IsConnected) return;

            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost,
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
                RequestedHeartbeat = TimeSpan.FromSeconds(60)
            };

            _connection = await factory.CreateConnectionAsync(ct);

            _connection.ConnectionShutdownAsync += OnConnectionShutdown;
            _connection.CallbackExceptionAsync += OnCallbackException;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IChannel> CreateChannelAsync(CancellationToken ct = default)
    {
        if (!IsConnected)
            await ConnectAsync(ct);

        return await Connection.CreateChannelAsync(cancellationToken: ct);
    }

    private Task OnConnectionShutdown(object? sender, ShutdownEventArgs e) => Task.CompletedTask;
    private Task OnCallbackException(object? sender, CallbackExceptionEventArgs e) => Task.CompletedTask;

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _connection?.Dispose();
        _lock?.Dispose();
    }
}