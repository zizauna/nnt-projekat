using Api.Seed;
using Application.Clanovi.Commands;
using Application.Clanovi.Queries;
using Application.Eksperiment;
using Domen;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/menadzer")]
[ApiController]
[Authorize(Roles = Uloge.Menadzer)]
public class MenadzerController : ControllerBase
{
    private readonly ISender sender;

    public MenadzerController(ISender sender)
    {
        this.sender = sender;
    }

    [HttpGet("clanovi/{id:int}/istorija")]
    public async Task<IActionResult> GetIstorija([FromRoute] int id)
    {
        var istorija = await sender.Send(new GetIstorijaClanaQuery(id));
        return istorija is null ? NotFound() : Ok(istorija);
    }

    // ---------------- Alati za eksperiment ----------------

    [HttpGet("stanje")]
    public async Task<IActionResult> GetStanje()
        => Ok(await sender.Send(new GetStanjeBazeQuery()));

    /// Vraća bazu u početno stanje pre svakog ponavljanja merenja (samo u Development okruženju).
    [HttpPost("reset")]
    public async Task<IActionResult> Reset([FromServices] IWebHostEnvironment env, [FromServices] IServiceProvider services)
    {
        if (!env.IsDevelopment())
        {
            return NotFound();
        }

        await PocetniPodaci.PripremiBazuAsync(services, resetuj: true);
        return NoContent();
    }

    [HttpGet("clanovi/obrisani")]
    public async Task<IActionResult> GetObrisani()
    => Ok(await sender.Send(new GetObrisaniClanoviQuery()));

    [HttpPost("clanovi/{id:int}/vrati")]
    public async Task<IActionResult> Vrati([FromRoute] int id)
    {
        await sender.Send(new VratiObrisanogClanaCommand(id));
        return NoContent();
    }
}
