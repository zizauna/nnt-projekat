using Domen;
using Application.Interfejsi;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Treninzi.Queries
{
    public record GetTreninziQuery : IRequest<List<TreningDTO>>;

    public class GetTreninziQueryHandler : IRequestHandler<GetTreninziQuery, List<TreningDTO>>
    {
        private readonly IUnitOfWork uow;
        public GetTreninziQueryHandler(IUnitOfWork uow) => this.uow = uow;

        public async Task<List<TreningDTO>> Handle(GetTreninziQuery request, CancellationToken cancellationToken)
        {
            var treninzi = await uow.Treninzi.GetSveSaRezervacijamaAsync(cancellationToken);

            //slobodna mesta = kapacitet minus AKTIVNE rezervacije (otkazane se ne računaju)
            return treninzi
                .Select(t => new TreningDTO(
                    t.Id, t.Naziv, t.Pocetak, t.Kapacitet,
                    t.Kapacitet - t.Rezervacije.Count(r => r.Status == StatusRezervacije.Aktivna)))
                .ToList();
        }
    }
}
