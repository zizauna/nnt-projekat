using Application.Auth;
using Application.Interfejsi;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastruktura.Autentifikacija
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtOptions jwt;

        public JwtTokenService(IOptions<JwtOptions> jwt)
        {
            this.jwt = jwt.Value;
        }

        public string GenerisiToken(string korisnickoIme, IEnumerable<string> uloge)
        {
            var claims = new List<Claim> { new(ClaimTypes.Name, korisnickoIme) };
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
