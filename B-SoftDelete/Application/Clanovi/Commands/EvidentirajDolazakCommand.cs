using Application.Exceptions;
using Domen;
using Application.Interfejsi;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi.Commands
{
    public record EvidentirajDolazakCommand(int ClanId) : IRequest<int>;

    public class EvidentirajDolazakCommandHandler : IRequestHandler<EvidentirajDolazakCommand, int>
    {
        private readonly IUnitOfWork uow;

        public EvidentirajDolazakCommandHandler(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<int> Handle(EvidentirajDolazakCommand request, CancellationToken cancellationToken)
        {
            var clan = await uow.Clanovi.GetByIdAsync(request.ClanId, cancellationToken)
                ?? throw new NijePronadjenoException($"Član {request.ClanId} ne postoji.");

            var sada = DateTime.Now;
            if (clan.ClanarinaVaziDo is null || clan.ClanarinaVaziDo < sada)
            {
                throw new PoslovnoPraviloException("Članarina je istekla.");
            }

            var dolazak = new Dolazak { ClanId = clan.Id, Vreme = sada };
            uow.Dolasci.Add(dolazak);

            await uow.SaveChangesAsync(cancellationToken);
            return dolazak.Id;
        }
    }
}
