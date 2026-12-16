using Application.Clanovi.Commands;
using Application.Clanovi.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Domen;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;


// ...
[Route("api/clanovi")]          
[ApiController]
[Authorize(Roles = Uloge.RecepcionerIliMenadzer)]
public class ClanoviController : ControllerBase
{
    private readonly ISender sender;

    public ClanoviController(ISender sender)
    {
        this.sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await sender.Send(new GetClanoviQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var clan = await sender.Send(new GetClanByIdQuery(id));
        return clan is null ? NotFound() : Ok(clan);
    }

    [HttpPost]
    public async Task<IActionResult> Kreiraj([FromBody] KreirajClanaCommand command)
    {
        var id = await sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Izmeni([FromRoute] int id, [FromBody] IzmeniClanaCommand command)
    {
        command.Id = id;
        return await sender.Send(command) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Obrisi([FromRoute] int id)
        => await sender.Send(new ObrisiClanaCommand(id)) ? NoContent() : NotFound();

    [HttpPost("{id:int}/uplate")]
    public async Task<IActionResult> DodajUplatu([FromRoute] int id, [FromBody] DodajUplatuCommand command)
    {
        command.ClanId = id;
        var uplataId = await sender.Send(command);
        return StatusCode(StatusCodes.Status201Created, new { id = uplataId });
    }

    [HttpPost("{id:int}/dolasci")]
    public async Task<IActionResult> EvidentirajDolazak([FromRoute] int id)
    {
        var dolazakId = await sender.Send(new EvidentirajDolazakCommand(id));
        return StatusCode(StatusCodes.Status201Created, new { id = dolazakId });
    }
}
