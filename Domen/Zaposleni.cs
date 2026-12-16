using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domen
{

    public class Zaposleni : IdentityUser
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
    }
}
