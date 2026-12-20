using Domen;
using Infrastruktura;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Api.Seed;

public static class PocetniPodaci
{

    public static async Task PripremiBazuAsync(IServiceProvider services, bool resetuj)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FitnesContext>();

        if (resetuj)
        {
            await context.Database.EnsureDeletedAsync();
        }

        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            await NapuniZaposleneAsync(scope.ServiceProvider);
        }
        if (!await context.Clanovi.IgnoreQueryFilters().AnyAsync())
        {
            await NapuniPodatkeAsync(context);
        }
    }
    private static async Task NapuniZaposleneAsync(IServiceProvider sp)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<Zaposleni>>();

        foreach (var uloga in new[] { Uloge.Menadzer, Uloge.Recepcioner })
        {
            if (!await roleManager.RoleExistsAsync(uloga))
            {
                await roleManager.CreateAsync(new IdentityRole(uloga));
            }
        }

        await KreirajZaposlenogAsync(userManager, "menadzer", "menadzer123", "Milan", "Milanović", Uloge.Menadzer);
        await KreirajZaposlenogAsync(userManager, "recepcija", "recepcija123", "Rada", "Radić", Uloge.Recepcioner);
    }
    private static async Task KreirajZaposlenogAsync(
        UserManager<Zaposleni> userManager, string korisnickoIme, string lozinka, string ime, string prezime, string uloga)
    {
        var zaposleni = new Zaposleni
        {
            UserName = korisnickoIme,
            Email = $"{korisnickoIme}@fitnes.rs",
            Ime = ime,
            Prezime = prezime
        };

        var rezultat = await userManager.CreateAsync(zaposleni, lozinka);
        if (!rezultat.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", rezultat.Errors.Select(e => e.Description)));
        }
        await userManager.AddToRoleAsync(zaposleni, uloga);
    }

    private static async Task NapuniPodatkeAsync(FitnesContext context)
    {
        var sada = DateTime.Now;

        var joga = new GrupniTrening { Naziv = "Joga", Pocetak = sada.Date.AddDays(1).AddHours(18), Kapacitet = 3 };
        var spinning = new GrupniTrening { Naziv = "Spinning", Pocetak = sada.Date.AddDays(2).AddHours(19), Kapacitet = 10 };
        var pilates = new GrupniTrening { Naziv = "Pilates", Pocetak = sada.Date.AddDays(-1).AddHours(17), Kapacitet = 8 }; // već prošao
        context.Treninzi.AddRange(joga, spinning, pilates);

        Clan Napravi(string ime, string prezime, string email, string kartica, int brojUplata, int brojDolazaka)
        {
            var clan = new Clan
            {
                Ime = ime,
                Prezime = prezime,
                Email = email,
                BrojKartice = kartica,
                DatumUclanjenja = sada.AddMonths(-(brojUplata + 1)),
                ClanarinaVaziDo = brojUplata > 0 ? sada.AddDays(25) : null
            };
            for (int i = 0; i < brojUplata; i++)
            {
                clan.Uplate.Add(new Uplata { Iznos = 3500m, BrojMeseci = 1, Datum = sada.AddMonths(-i).AddDays(-5) });
            }
            for (int i = 0; i < brojDolazaka; i++)
            {
                clan.Dolasci.Add(new Dolazak { Vreme = sada.Date.AddDays(-(2 * i + 1)).AddHours(17) });
            }
            return clan;
        }

        void Rezervisi(Clan clan, GrupniTrening trening)
            => clan.Rezervacije.Add(new Rezervacija
            {
                GrupniTrening = trening,
                DatumPrijave = sada.AddDays(-2),
                Status = StatusRezervacije.Aktivna
            });

        // Prvih 5 su članovi nad kojima se radi eksperiment brisanja
        var una = Napravi("Una", "Žiža", "una@fitnes.rs", "K-0001", 0, 0);           // bez istorije
        var marko = Napravi("Marko", "Marković", "marko@fitnes.rs", "K-0002", 3, 10);
        var jelena = Napravi("Jelena", "Jovanović", "jelena@fitnes.rs", "K-0003", 2, 5); // buduće rezervacije
        var nikola = Napravi("Nikola", "Nikolić", "nikola@fitnes.rs", "K-0004", 1, 2);   // prošla rezervacija
        var ivana = Napravi("Ivana", "Ilić", "ivana@fitnes.rs", "K-0005", 4, 20);         // test ponovnog upisa
        var petar = Napravi("Petar", "Petrović", "petar@fitnes.rs", "K-0006", 1, 3);
        var milica = Napravi("Milica", "Milić", "milica@fitnes.rs", "K-0007", 2, 6);
        var stefan = Napravi("Stefan", "Stefanović", "stefan@fitnes.rs", "K-0008", 1, 1);
        var teodora = Napravi("Teodora", "Todorović", "teodora@fitnes.rs", "K-0009", 3, 8);
        var luka = Napravi("Luka", "Lukić", "luka@fitnes.rs", "K-0010", 1, 0);

        Rezervisi(jelena, joga);
        Rezervisi(jelena, spinning);
        Rezervisi(ivana, joga);
        Rezervisi(milica, joga);     // Joga je sada puna (3/3)
        Rezervisi(nikola, pilates);  // prošli trening
        Rezervisi(teodora, spinning);
        Rezervisi(teodora, pilates);

        context.Clanovi.AddRange(una, marko, jelena, nikola, ivana, petar, milica, stefan, teodora, luka);
        await context.SaveChangesAsync();
    }
}
