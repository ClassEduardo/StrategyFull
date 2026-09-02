using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Strategy.Application.Interface;
using Strategy.Domain.DTOs;

namespace Strategy.Api.Controller;


[ApiController]
[Route("aluno")]
public class AlunoController(
    IMessageStrategyFactory context
) : ControllerBase
{
    private readonly IMessageStrategyFactory _context = context;
    [HttpPost("create")]
    public async Task<IActionResult> CraeteAluno([FromBody] Event bodyEvent, CancellationToken ct)
    {
        try
        {
            await _context.ExecuteAsync(bodyEvent.Type, bodyEvent.Message, ct);
            return Ok();
        }
        catch (OperationCanceledException)
        {
            return StatusCode(408, "Request timeout");
        }
    }
}