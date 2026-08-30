using Strategy.Application.Interface;

namespace Strategy.Application.Strategies;

public class UpdateAlunoStrategy : IMessageStrategy
{
    public string Type => "UpdateAlunoStrategy";

    public Task ExecuteAsync(string message, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}