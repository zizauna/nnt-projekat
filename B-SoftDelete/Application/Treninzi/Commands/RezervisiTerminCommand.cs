using Application.Exceptions;
using Domen;
using Application.Interfejsi;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.Treninzi.Commands
{
    public class RezervisiTerminCommand : IRequest
    {
        [JsonIgnore] // dolazi iz adrese: api/treninzi/2/rezervacije
        public int TreningId { get; set; }

        public int ClanId { get; set; }
    }

    public class RezervisiTerminValidator : AbstractValidator<RezervisiTerminCommand>
    {
        public RezervisiTerminValidator()
        {
            RuleFor(x => x.ClanId).GreaterThan(0);
        }
    }

    public class RezervisiTerminCommandHandler : IRequestHandler<RezervisiTerminCommand>
    {
        private readonly IUnitOfWork uow;
        public RezervisiTerminCommandHandler(IUnitOfWork uow) => this.uow = uow;

        public async Task Handle(RezervisiTerminCommand request, CancellationToken cancellationToken)
        {
            _ = await uow.Clanovi.GetByIdAsync(request.ClanId, cancellationToken)
                ?? throw new NijePronadjenoException($"Član {request.ClanId} ne postoji.");

            var trening = await uow.Treninzi.GetSaRezervacijamaAsync(request.TreningId, cancellationToken)
                ?? throw new NijePronadjenoException($"Trening {request.TreningId} ne postoji.");

            if (trening.Pocetak <= DateTime.Now)
            {
                throw new PoslovnoPraviloException("Trening je već počeo ili je završen.");
            }

            var postojeca = trening.Rezervacije.SingleOrDefault(r => r.ClanId == request.ClanId);
            if (postojeca?.Status == StatusRezervacije.Aktivna)
            {
                throw new KonfliktException("Član je već prijavljen na ovaj trening.");
            }

            var zauzeto = trening.Rezervacije.Count(r => r.Status == StatusRezervacije.Aktivna);
            if (zauzeto >= trening.Kapacitet)
            {
                throw new KonfliktException("Nema slobodnih mesta na ovom treningu.");
            }

            if (postojeca is not null)
            {
                //ranije otkazana rezervacija se ponovo aktivira
                postojeca.Status = StatusRezervacije.Aktivna;
                postojeca.DatumPrijave = DateTime.Now;
            }
            else
            {
                trening.Rezervacije.Add(new Rezervacija
                {
                    ClanId = request.ClanId,
                    GrupniTreningId = trening.Id,
                    DatumPrijave = DateTime.Now,
                    Status = StatusRezervacije.Aktivna
                });
            }

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
