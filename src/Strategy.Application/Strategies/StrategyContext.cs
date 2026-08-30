using Strategy.Application.Interface;
using Strategy.Domain.DTOs;

namespace Strategy.Application.Strategies;

public class StrategyContext(
    IEnumerable<IMessageStrategy> strategies
) : IStrategyContext
{
    private readonly Dictionary<string, IMessageStrategy> _strategies =
        strategies.ToDictionary(x => x.Type, StringComparer.OrdinalIgnoreCase);

    public Task ExecuteAsync(
        Event eventReceived,
        CancellationToken cancellationToken
    )
    {
        if (!_strategies.TryGetValue(eventReceived.Type, out var strategy))
        {
            throw new InvalidOperationException(
                $"Strategy '{eventReceived.Type}' não encontrada.");
        };

        return strategy.ExecuteAsync(eventReceived.Message, cancellationToken);
    } 
}