using Application.Exceptions;
using Application.Interfejsi;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi.Commands;

public record VratiObrisanogClanaCommand(int Id) : IRequest;

public class VratiObrisanogClanaCommandHandler : IRequestHandler<VratiObrisanogClanaCommand>
{
    private readonly IUnitOfWork uow;

    public VratiObrisanogClanaCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(VratiObrisanogClanaCommand request, CancellationToken cancellationToken)
    {
        var clan = await uow.Clanovi.GetUkljucujuciObrisaneAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException($"Član {request.Id} ne postoji ni među obrisanima.");

        if (!clan.IsDeleted)
        {
            throw new KonfliktException($"Član {request.Id} nije obrisan.");
        }

        // Dok je bio obrisan, neko je možda upisan sa istim email-om ili karticom
        if (await uow.Clanovi.EmailZauzetAsync(clan.Email, clan.Id, cancellationToken))
        {
            throw new KonfliktException($"Član ne može da se vrati: aktivan član sa email-om {clan.Email} već postoji.");
        }
        if (await uow.Clanovi.BrojKarticeZauzetAsync(clan.BrojKartice, clan.Id, cancellationToken))
        {
            throw new KonfliktException($"Član ne može da se vrati: kartica {clan.BrojKartice} je dodeljena drugom članu.");
        }

        clan.IsDeleted = false;
        clan.DeletedAt = null;
        clan.DeletedBy = null;

        await uow.SaveChangesAsync(cancellationToken);
    }
}
