using Strategy.Application.Interface;
using Strategy.Domain.DTOs;
using Strategy.Infrastructure.Interfaces;

namespace Strategy.Infrastructure.Consumers;

public class AlunoConsumer(
    IRabbitMqConnection rabbitMqConnection,
    IStrategyContext strategyContext
) : ConsumerBase<Event>(rabbitMqConnection)
{
    protected override string QueueName => "Strategy.Queue";
    private readonly IStrategyContext _strategyContext = strategyContext;

    protected override async Task HandleAsync(Event eventReceived, CancellationToken cancellationToken)
    {
        await _strategyContext.ExecuteAsync(eventReceived, cancellationToken);
    }
}