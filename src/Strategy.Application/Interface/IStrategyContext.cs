using Strategy.Domain.DTOs;

namespace Strategy.Application.Interface;

public interface IStrategyContext
{
    Task ExecuteAsync(Event eventReceived, CancellationToken cancellationToken);
}