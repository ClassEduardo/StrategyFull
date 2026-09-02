using Microsoft.Extensions.DependencyInjection;
using Strategy.Application.Interface;
using Strategy.Domain.DTOs;

namespace Strategy.Application.Strategies;

public class MessageStrategyFactory(
    IServiceProvider serviceProvider
) : IMessageStrategyFactory
{
    public async Task ExecuteAsync(
        string strategyType,
        string eventReceived,
        CancellationToken cancellationToken
    )
    {
        using var scope = serviceProvider.CreateScope();

        var strategies = scope.ServiceProvider.GetRequiredService<IEnumerable<IMessageStrategy>>();
        var strategy = strategies.FirstOrDefault(s => s.Type == strategyType)
            ?? throw new InvalidOperationException($"Strategy '{strategyType}' não encontrada.");

        await strategy.ExecuteAsync(eventReceived, cancellationToken);
    }
}