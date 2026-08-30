using Strategy.Domain.DTOs;

namespace Strategy.Application.Interface;

public interface IStrategyContext
{
    public Task ExecuteAsync(
        Event eventReceived,
        CancellationToken cancellationToken
    );
}