namespace Api.Controllers;

using Application.Treninzi.Commands;
using Application.Treninzi.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[Route("api/treninzi")]
[ApiController]
public class TreninziController : ControllerBase
{
    private readonly ISender sender;

    public TreninziController(ISender sender)
    {
        this.sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await sender.Send(new GetTreninziQuery()));

    [HttpPost("{id:int}/rezervacije")]
    public async Task<IActionResult> Rezervisi([FromRoute] int id, [FromBody] RezervisiTerminCommand command)
    {
        command.TreningId = id;
        await sender.Send(command);
        return StatusCode(StatusCodes.Status201Created);
    }
}
