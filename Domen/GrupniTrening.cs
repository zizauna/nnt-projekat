using System;
using System.Collections.Generic;
using System.Text;

namespace Domen
{
    public class GrupniTrening
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = "";
        public DateTime Pocetak { get; set; }
        public int Kapacitet { get; set; }
        public List<Rezervacija> Rezervacije { get; set; } = [];
    }
}
