using Domen.Interfejsi;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi.Queries
{
    // ---------- Svi članovi ----------
    public record GetClanoviQuery : IRequest<List<ClanDto>>;

    public class GetClanoviQueryHandler : IRequestHandler<GetClanoviQuery, List<ClanDto>>
    {
        private readonly IUnitOfWork uow;
        public GetClanoviQueryHandler(IUnitOfWork uow) => this.uow = uow;

        public async Task<List<ClanDto>> Handle(GetClanoviQuery request, CancellationToken cancellationToken)
            => (await uow.Clanovi.GetAllAsync(cancellationToken)).Select(ClanDto.Iz).ToList();
    }

    // ---------- Jedan član ----------
    public record GetClanByIdQuery(int Id) : IRequest<ClanDto?>;

    public class GetClanByIdQueryHandler : IRequestHandler<GetClanByIdQuery, ClanDto?>
    {
        private readonly IUnitOfWork uow;
        public GetClanByIdQueryHandler(IUnitOfWork uow) => this.uow = uow;

        public async Task<ClanDto?> Handle(GetClanByIdQuery request, CancellationToken cancellationToken)
        {
            var clan = await uow.Clanovi.GetByIdAsync(request.Id, cancellationToken);
            return clan is null ? null : ClanDto.Iz(clan);
        }
    }
}
