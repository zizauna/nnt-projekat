using Application.Interfejsi;

namespace Api.Servisi
{
    public class TrenutniKorisnik : ITrenutniKorisnik
    {
        private readonly IHttpContextAccessor accessor;

        public TrenutniKorisnik(IHttpContextAccessor accessor)
        {
            this.accessor = accessor;
        }

        // Van HTTP zahteva (npr. BackgroundService) nema prijavljenog korisnika
        public string KorisnickoIme => accessor.HttpContext?.User.Identity?.Name ?? "sistem";
    }
}
