using Application.Exceptions;
using Application.Interfejsi;
using Domen;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth
{
    public class LoginCommand : IRequest<string>
    {
        public string KorisnickoIme { get; set; } = "";
        public string Lozinka { get; set; } = "";
    }

    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.KorisnickoIme).NotEmpty();
            RuleFor(x => x.Lozinka).NotEmpty();
        }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly UserManager<Zaposleni> userManager;
        private readonly ITokenService tokenService;

        public LoginCommandHandler(UserManager<Zaposleni> userManager, ITokenService tokenService)
        {
            this.userManager = userManager;
            this.tokenService = tokenService;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var korisnik = await userManager.FindByNameAsync(request.KorisnickoIme);
            if (korisnik is null || !await userManager.CheckPasswordAsync(korisnik, request.Lozinka))
            {
                throw new AuthException();
            }

            var uloge = await userManager.GetRolesAsync(korisnik);
            return tokenService.GenerisiToken(korisnik.UserName!, uloge);
        }
    }
}
