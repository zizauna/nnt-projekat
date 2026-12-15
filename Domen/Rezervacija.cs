using System;
using System.Collections.Generic;
using System.Text;

namespace Domen
{
    public class Rezervacija
    {
        public int ClanId { get; set; }
        public Clan? Clan { get; set; }

        public int GrupniTreningId { get; set; }
        public GrupniTrening? GrupniTrening { get; set; }

        public DateTime DatumPrijave { get; set; }
        public StatusRezervacije Status { get; set; } = StatusRezervacije.Aktivna;
    }
    public enum StatusRezervacije
    {
        Aktivna,
        Otkazana,
        OtkazanaBrisanjemClana
    }
}
