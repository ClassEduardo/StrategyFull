
using Newtonsoft.Json;
using Strategy.Application.Interface;
using Strategy.Domain.DTOs;
using Strategy.Domain.Entities;
using Strategy.Domain.Repository;

namespace Strategy.Application.Strategies;

public class CreateAlunoStrategy(
    IRepositoryBase<Aluno> alunoRepository
) : IMessageStrategy
{
    private readonly IRepositoryBase<Aluno> _alunoRepository = alunoRepository; 
    public string Type => "CreateAlunoStrategy";

    public async Task ExecuteAsync(string message, CancellationToken ct)
    {
        var alunoToCreate = JsonConvert.DeserializeObject<Aluno>(message) 
            ?? throw new Exception("Objeto aluno inválido");

        await _alunoRepository.AddAsync(alunoToCreate, ct);
    }
}