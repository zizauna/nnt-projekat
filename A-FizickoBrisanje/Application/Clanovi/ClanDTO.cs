using Domen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi
{
    public record ClanDto(int Id, string Ime, string Prezime, string Email, 
        string BrojKartice, DateTime? ClanarinaVaziDo)
    {
        public static ClanDto Iz(Clan c) => new(c.Id, c.Ime, c.Prezime, c.Email, 
            c.BrojKartice, c.ClanarinaVaziDo);
    }
}
