using Application.Exceptions;
using Domen;
using Application.Interfejsi;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.Clanovi.Commands;

public class DodajUplatuCommand : IRequest<int>
{
    [JsonIgnore] //iz adrese: api/clanovi/5/uplate
    public int ClanId { get; set; }

    public decimal Iznos { get; set; }
    public int BrojMeseci { get; set; } = 1;
}

public class DodajUplatuValidator : AbstractValidator<DodajUplatuCommand>
{
    public DodajUplatuValidator()
    {
        RuleFor(x => x.Iznos).GreaterThan(0).WithMessage("Iznos mora biti veći od nule.");
        RuleFor(x => x.BrojMeseci).InclusiveBetween(1, 12);
    }
}

public class DodajUplatuCommandHandler : IRequestHandler<DodajUplatuCommand, int>
{
    private readonly IUnitOfWork uow;

    public DodajUplatuCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<int> Handle(DodajUplatuCommand request, CancellationToken cancellationToken)
    {
        var clan = await uow.Clanovi.GetByIdAsync(request.ClanId, cancellationToken)
            ?? throw new NijePronadjenoException($"Član {request.ClanId} ne postoji.");

        //ako clanarina još vazi, produzava se od datuma isteka; ako je istekla onda od danas.
        var sada = DateTime.Now;
        var od = clan.ClanarinaVaziDo > sada ? clan.ClanarinaVaziDo.Value : sada;
        clan.ClanarinaVaziDo = od.AddMonths(request.BrojMeseci);

        var uplata = new Uplata
        {
            ClanId = clan.Id,
            Iznos = request.Iznos,
            BrojMeseci = request.BrojMeseci,
            Datum = sada
        };
        uow.Uplate.Add(uplata);

        await uow.SaveChangesAsync(cancellationToken);
        return uplata.Id;
    }
}
