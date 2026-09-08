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
        // Cria um novo escopo
        using var scope = serviceProvider.CreateScope();

        // Obtem os tipos com base na key "eventReceived.Type"
        var strategy = scope.ServiceProvider.GetKeyedService<IMessageStrategy>(eventReceived.Type)
            ?? throw new InvalidOperationException(
                $"Strategy '{eventReceived.Type}' não encontrada.");

        await strategy.ExecuteAsync(eventReceived.Message, cancellationToken);
    }
}