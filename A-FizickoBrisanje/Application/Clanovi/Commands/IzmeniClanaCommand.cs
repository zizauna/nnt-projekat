using Application.Exceptions;
using Application.Interfejsi;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.Clanovi.Commands
{
    public class IzmeniClanaCommand : IRequest<bool>
    {
        [JsonIgnore] 
        public int Id { get; set; }

        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class IzmeniClanaValidator : AbstractValidator<IzmeniClanaCommand>
    {
        public IzmeniClanaValidator()
        {
            RuleFor(x => x.Ime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Prezime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
        }
    }

    public class IzmeniClanaCommandHandler : IRequestHandler<IzmeniClanaCommand, bool>
    {
        private readonly IUnitOfWork uow;

        public IzmeniClanaCommandHandler(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<bool> Handle(IzmeniClanaCommand request, CancellationToken cancellationToken)
        {
            var clan = await uow.Clanovi.GetByIdAsync(request.Id, cancellationToken);
            if (clan is null)
            {
                return false;
            }

            if (await uow.Clanovi.EmailZauzetAsync(request.Email, request.Id, cancellationToken))
            {
                throw new KonfliktException($"Član sa email-om {request.Email} već postoji.");
            }

            clan.Ime = request.Ime;
            clan.Prezime = request.Prezime;
            clan.Email = request.Email;

            await uow.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
