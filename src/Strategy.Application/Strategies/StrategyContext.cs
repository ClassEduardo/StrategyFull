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
        CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();

        var strategy = scope.ServiceProvider.GetKeyedService<IMessageStrategy>(eventReceived.Type)
            ?? throw new InvalidOperationException(
                $"Strategy '{eventReceived.Type}' não encontrada.");

        await strategy.ExecuteAsync(eventReceived.Message, cancellationToken);
    }
}