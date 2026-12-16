using Application.Exceptions;
using Domen;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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
        private readonly JwtOptions jwt;

        public LoginCommandHandler(UserManager<Zaposleni> userManager, IOptions<JwtOptions> jwt)
        {
            this.userManager = userManager;
            this.jwt = jwt.Value;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var korisnik = await userManager.FindByNameAsync(request.KorisnickoIme);
            if (korisnik is null || !await userManager.CheckPasswordAsync(korisnik, request.Lozinka))
            {
                throw new AuthException();
            }

            // Claims = podaci upisani u token: ko je korisnik i koje uloge ima
            var uloge = await userManager.GetRolesAsync(korisnik);
            var claims = new List<Claim> { new(ClaimTypes.Name, korisnik.UserName!) };
            claims.AddRange(uloge.Select(u => new Claim(ClaimTypes.Role, u)));

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Kljuc)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(jwt.TrajanjeMinuta),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
