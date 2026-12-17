using Domen.Interfejsi;

namespace Domen
{
    public class Clan:ISoftDelete
    {
        public int Id { get; set; }
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Email { get; set; } = "";
        public string BrojKartice { get; set; } = "";
        public DateTime DatumUclanjenja { get; set; }
        public DateTime? ClanarinaVaziDo { get; set; }

        // 1:N – jedan član ima više uplata i više dolazaka
        public List<Uplata> Uplate { get; set; } = [];
        public List<Dolazak> Dolasci { get; set; } = [];

        // M:N – član se prijavljuje na više treninga, preko Rezervacije
        public List<Rezervacija> Rezervacije { get; set; } = [];

        // Soft delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }

    }
}
