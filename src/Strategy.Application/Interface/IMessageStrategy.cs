namespace Strategy.Application.Interface;

public interface IMessageStrategy
{
    Task ExecuteAsync(
        string message,
        CancellationToken cancellationToken);
}