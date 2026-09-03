using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Strategy.Application.Interface;
using Strategy.Domain.DTOs;

namespace Strategy.Application.Strategies;

public class StrategyContext(
    IServiceProvider serviceProvider
) : IStrategyContext
{
    public async Task ExecuteAsync(
        Event eventReceived,
        CancellationToken cancellationToken
    )
    {
        using var scope = serviceProvider.CreateScope();
        
        var strategies = scope.ServiceProvider.GetRequiredService<IEnumerable<IMessageStrategy>>();
        // Dictionary é -> O(1) - mais rápido
        // FirstOrDefault é -> O(n) - itera a coleção
        var strategyDict = strategies.ToDictionary(x => x.Type, StringComparer.OrdinalIgnoreCase);

        if (!strategyDict.TryGetValue(eventReceived.Type, out var strategy))
        {
            throw new InvalidOperationException(
                $"Strategy '{eventReceived.Type}' não encontrada.");
        }

        await strategy.ExecuteAsync(eventReceived.Message, cancellationToken);
    }
}