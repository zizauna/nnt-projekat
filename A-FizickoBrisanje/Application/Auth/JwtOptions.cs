using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth
{
    public class JwtOptions
    {
        public const string Sekcija = "Jwt";

        public string Kljuc { get; set; } = "";
        public int TrajanjeMinuta { get; set; } = 120;
    }
}
