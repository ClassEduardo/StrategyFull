using Strategy.Application.Interface;
using Strategy.Domain.DTOs;
using Strategy.Infrastructure.Interfaces;

namespace Strategy.Infrastructure.Consumers;

public class AlunoConsumer(
    IRabbitMqConnection rabbitMqConnection,
    IMessageStrategyFactory strategyContext
) : ConsumerBase<Event>(rabbitMqConnection)
{
    protected override string QueueName => "Strategy.Queue";
    private readonly IMessageStrategyFactory _strategyContext = strategyContext;

    protected override async Task HandleAsync(Event receivedEvent, CancellationToken cancellationToken)
    {
        await _strategyContext.ExecuteAsync(receivedEvent.Type, receivedEvent.Message, cancellationToken);
    }
}