using Strategy.Domain.DTOs;

namespace Strategy.Application.Interface;

public interface IMessageStrategyFactory
{
    Task ExecuteAsync(string strategyType, string message, CancellationToken ct);
}