using RabbitMQ.Client;

namespace Strategy.Infrastructure.Interfaces;

public interface IRabbitMqConnection : IDisposable
{
    bool IsConnected { get; }
    Task<IChannel> CreateChannelAsync(CancellationToken ct = default);
}