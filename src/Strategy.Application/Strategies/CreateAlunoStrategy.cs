
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Strategy.Application.Interface;
using Strategy.Domain.DTOs;
using Strategy.Domain.Entities;
using Strategy.Domain.Repository;

namespace Strategy.Application.Strategies;

public class CreateAlunoStrategy(
    IRepositoryBase<Aluno> alunoRepository,
    ILogger<CreateAlunoStrategy> logger
) : IMessageStrategy
{
    private readonly IRepositoryBase<Aluno> _alunoRepository = alunoRepository;
    private readonly ILogger<CreateAlunoStrategy> _logger = logger;
    public string Type => "CreateAlunoStrategy";

    public async Task ExecuteAsync(string message, CancellationToken ct)
    {
        try
        {
            var alunoToCreate = JsonConvert.DeserializeObject<Aluno>(message)
                ?? throw new ArgumentException("Objeto aluno inválido");

            await _alunoRepository.AddAsync(alunoToCreate, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao processar mensagem de aluno. Message: {Message}", message);
            throw;
        }
    }
}