using Application.Interfejsi;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clanovi
{
    public record ClanIstorijaDTO(int ClanId, string ImePrezime, int BrojUplata, decimal UkupnoUplaceno, int BrojDolazaka, int BrojRezervacija)
    {
        public static ClanIstorijaDTO Iz(ClanIstorija i)
            => new(i.ClanId, i.ImePrezime, i.BrojUplata, i.UkupnoUplaceno, i.BrojDolazaka, i.BrojRezervacija);
    }
}
