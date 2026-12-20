using Domen;
using Application.Interfejsi;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi.Commands
{
    public record ObrisiClanaCommand(int Id) : IRequest<bool>;

    public class ObrisiClanaCommandHandler : IRequestHandler<ObrisiClanaCommand, bool>
    {
        private readonly IUnitOfWork uow;

        public ObrisiClanaCommandHandler(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<bool> Handle(ObrisiClanaCommand request, CancellationToken cancellationToken)
        {
            var clan = await uow.Clanovi.GetSaRezervacijamaAsync(request.Id, cancellationToken);
            if (clan is null)
            {
                return false;
            }

            // obrisan clan ne sme da drzi mesto na buducim treninzima
            var sada = DateTime.Now;
            foreach (var r in clan.Rezervacije.Where(r =>
                         r.Status == StatusRezervacije.Aktivna && r.GrupniTrening!.Pocetak > sada))
            {
                r.Status = StatusRezervacije.OtkazanaBrisanjemClana;
            }

            uow.Clanovi.Remove(clan);
            await uow.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
