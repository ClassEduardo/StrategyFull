namespace Strategy.Application.Interface;

public interface IMessageStrategy
{
    string Type { get; }

    Task ExecuteAsync(
        string message,
        CancellationToken cancellationToken);
}