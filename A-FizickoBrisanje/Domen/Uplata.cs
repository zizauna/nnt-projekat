using System;
using System.Collections.Generic;
using System.Text;

namespace Domen
{
    public class Uplata
    {
        public int Id { get; set; }
        public decimal Iznos { get; set; }
        public int BrojMeseci { get; set; }
        public DateTime Datum { get; set; }

        public int ClanId { get; set; }
        public Clan? Clan { get; set; }
    }
}
