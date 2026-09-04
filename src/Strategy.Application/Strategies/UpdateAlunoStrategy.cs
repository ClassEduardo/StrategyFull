using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Strategy.Application.Interface;
using Strategy.Domain.Entities;
using Strategy.Domain.Repository;

namespace Strategy.Application.Strategies;

public class UpdateAlunoStrategy(
        IRepositoryBase<Aluno> alunoRepository,
        ILogger<CreateAlunoStrategy> logger
) : IMessageStrategy
{
    public string Type => "UpdateAlunoStrategy";
    private readonly IRepositoryBase<Aluno> _alunoRepository = alunoRepository;
    private readonly ILogger<CreateAlunoStrategy> _logger = logger;

    public async Task ExecuteAsync(string message, CancellationToken cancellationToken)
    {
        try
        {
            var alunoToUpdate = JsonConvert.DeserializeObject<Aluno>(message)
                ?? throw new ArgumentException("Objeto aluno inválido");

            await _alunoRepository.UpdateAsync(alunoToUpdate, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao realizar update de aluno. Message: {Message}", message);
            throw;
        }
    }
}