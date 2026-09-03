using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Strategy.Application.Interface;
using Strategy.Domain.DTOs;

namespace Strategy.Api.Controller;


[ApiController]
[Route("aluno")]
public class AlunoController(
    IStrategyContext context
) : ControllerBase
{
    // private readonly IStrategyContext _context = context;
    // [HttpPost("create")]
    // public async Task<IActionResult> CraeteAluno([FromBody] Event bodyEvent, CancellationToken ct)
    // {
    //     try
    //     {
    //         await _context.ExecuteAsync(bodyEvent, ct);
    //         return Ok();
    //     }
    //     catch (OperationCanceledException)
    //     {
    //         return StatusCode(408, "Request timeout");
    //     }
    // }
}