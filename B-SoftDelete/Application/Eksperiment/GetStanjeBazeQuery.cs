using Domen;
using Application.Interfejsi;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Eksperiment
{
    public record StanjeBazeDto(bool SoftDeleteUkljucen, int Clanova, int ObrisanihClanova, int Uplata, int Dolazaka, int Rezervacija, int AktivnihRezervacija);

    public record GetStanjeBazeQuery : IRequest<StanjeBazeDto>;

    public class GetStanjeBazeQueryHandler : IRequestHandler<GetStanjeBazeQuery, StanjeBazeDto>
    {
        private readonly IUnitOfWork uow;
        private readonly SoftDeleteOptions softDelete;

        public GetStanjeBazeQueryHandler(IUnitOfWork uow, IOptions<SoftDeleteOptions> softDelete)
        {
            this.uow = uow;
            this.softDelete = softDelete.Value;
        }

        public async Task<StanjeBazeDto> Handle(GetStanjeBazeQuery request, CancellationToken cancellationToken)
        {
            var s = await uow.Statistika.GetStanjeAsync(cancellationToken);
            return new StanjeBazeDto(softDelete.Ukljucen, s.Clanova, s.ObrisanihClanova, s.Uplata, s.Dolazaka, s.Rezervacija, s.AktivnihRezervacija);
        }
    }
}
