using Application.Interfejsi;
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

    // ---------- Istorija člana (menadžer) ----------
    public record GetIstorijaClanaQuery(int Id) : IRequest<ClanIstorijaDTO?>;

    public class GetIstorijaClanaQueryHandler : IRequestHandler<GetIstorijaClanaQuery, ClanIstorijaDTO?>
    {
        private readonly IUnitOfWork uow;
        public GetIstorijaClanaQueryHandler(IUnitOfWork uow) => this.uow = uow;

        public async Task<ClanIstorijaDTO?> Handle(GetIstorijaClanaQuery request, CancellationToken cancellationToken)
        {
            var istorija = await uow.Clanovi.GetIstorijuAsync(request.Id, cancellationToken);
            return istorija is null ? null : ClanIstorijaDTO.Iz(istorija);
        }
    }

    // ---------- Obrisani članovi (menadžer) ----------
    public record GetObrisaniClanoviQuery : IRequest<List<ObrisanClanDto>>;

    public class GetObrisaniClanoviQueryHandler : IRequestHandler<GetObrisaniClanoviQuery, List<ObrisanClanDto>>
    {
        private readonly IUnitOfWork uow;
        public GetObrisaniClanoviQueryHandler(IUnitOfWork uow) => this.uow = uow;

        public async Task<List<ObrisanClanDto>> Handle(GetObrisaniClanoviQuery request, CancellationToken cancellationToken)
            => (await uow.Clanovi.GetObrisaneAsync(cancellationToken)).Select(ObrisanClanDto.Iz).ToList();
    }
}
