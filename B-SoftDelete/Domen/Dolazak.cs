using System;
using System.Collections.Generic;
using System.Text;

namespace Domen
{
    public class Dolazak
    {
        public int Id { get; set; }
        public DateTime Vreme { get; set; }

        public int ClanId { get; set; }
        public Clan? Clan { get; set; }
    }
}
