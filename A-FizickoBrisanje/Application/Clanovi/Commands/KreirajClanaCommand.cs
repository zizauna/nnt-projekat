using Application.Exceptions;
using Domen;
using Application.Interfejsi;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi.Commands
{
    public class KreirajClanaCommand : IRequest<int>
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Email { get; set; } = "";
        public string BrojKartice { get; set; } = "";
    }

    public class KreirajClanaValidator : AbstractValidator<KreirajClanaCommand>
    {
        public KreirajClanaValidator()
        {
            RuleFor(x => x.Ime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Prezime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.BrojKartice)
                .NotEmpty()
                .Matches(@"^K-\d{4}$").WithMessage("Broj kartice mora biti u formatu K-0000.");
        }
    }

    public class KreirajClanaCommandHandler : IRequestHandler<KreirajClanaCommand, int>
    {
        private readonly IUnitOfWork uow;

        public KreirajClanaCommandHandler(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<int> Handle(KreirajClanaCommand request, CancellationToken cancellationToken)
        {
            if (await uow.Clanovi.EmailZauzetAsync(request.Email, null, cancellationToken))
            {
                throw new KonfliktException($"Član sa email-om {request.Email} već postoji.");
            }
            if (await uow.Clanovi.BrojKarticeZauzetAsync(request.BrojKartice, null, cancellationToken))
            {
                throw new KonfliktException($"Kartica {request.BrojKartice} je već dodeljena.");
            }

            var clan = new Clan
            {
                Ime = request.Ime,
                Prezime = request.Prezime,
                Email = request.Email,
                BrojKartice = request.BrojKartice,
                DatumUclanjenja = DateTime.Now
            };

            uow.Clanovi.Add(clan);
            await uow.SaveChangesAsync(cancellationToken);
            return clan.Id;
        }
    }
}
