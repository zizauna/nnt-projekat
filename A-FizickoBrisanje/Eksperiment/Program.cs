using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

var adresa = args.Length > 0 ? args[0] : "http://localhost:5080";
var ponavljanja = args.Length > 1 ? int.Parse(args[1]) : 3;

using var http = new HttpClient { BaseAddress = new Uri(adresa) };

var tokenMenadzer = await Prijava("menadzer", "menadzer123");
var tokenRecepcija = await Prijava("recepcija", "recepcija123");

string[] ciljniEmailovi = ["una@fitnes.rs", "marko@fitnes.rs", "jelena@fitnes.rs", "nikola@fitnes.rs", "ivana@fitnes.rs"];

var izvestaj = new StringBuilder();
var oznakaVerzije = "";

for (int i = 1; i <= ponavljanja; i++)
{
    var reset = await Posalji(HttpMethod.Post, "api/menadzer/reset", tokenMenadzer);
    if (reset != HttpStatusCode.NoContent)
    {
        Console.WriteLine($"Reset baze nije uspeo ({(int)reset}). Da li Api radi u Development okruženju?");
        return;
    }

    var (tekst, verzija) = await Scenario(i);
    oznakaVerzije = verzija;
    Console.WriteLine(tekst);
    izvestaj.AppendLine(tekst);
}

var fajl = $"rezultati-{oznakaVerzije}-{DateTime.Now:yyyyMMdd-HHmmss}.md";
await File.WriteAllTextAsync(fajl, izvestaj.ToString());
Console.WriteLine($"Rezultati su sačuvani u: {Path.GetFullPath(fajl)}");

// =====================================================================

async Task<(string Tekst, string Verzija)> Scenario(int broj)
{
    var sb = new StringBuilder();

    var stanjePre = await Get<StanjeBaze>("api/menadzer/stanje", tokenMenadzer)
        ?? throw new InvalidOperationException("Ne mogu da pročitam stanje baze.");
    var verzija = stanjePre.SoftDeleteUkljucen ? "B" : "A";

    sb.AppendLine($"## Ponavljanje {broj} – verzija {verzija} " +
                  $"({(stanjePre.SoftDeleteUkljucen ? "soft delete" : "fizičko brisanje")}), {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
    sb.AppendLine();

    var clanovi = await Get<List<ClanDto>>("api/clanovi", tokenRecepcija) ?? [];
    var cilj = ciljniEmailovi.Select(e => clanovi.Single(c => c.Email == e)).ToList();

    // ---- PRE brisanja ----
    var istorijaPre = new Dictionary<int, Istorija?>();
    foreach (var c in cilj)
    {
        istorijaPre[c.Id] = await Get<Istorija>($"api/menadzer/clanovi/{c.Id}/istorija", tokenMenadzer);
    }
    var jogaPre = await SlobodnaMesta("Joga");

    // ---- Brisanje 5 članova (recepcija) ----
    var statusBrisanja = new Dictionary<int, HttpStatusCode>();
    foreach (var c in cilj)
    {
        statusBrisanja[c.Id] = await Posalji(HttpMethod.Delete, $"api/clanovi/{c.Id}", tokenRecepcija);
    }

    var jogaPosle = await SlobodnaMesta("Joga");
    var stanjePosle = await Get<StanjeBaze>("api/menadzer/stanje", tokenMenadzer);

    // ---- Ivana dolazi ponovo i upisuje se kao NOV član (isti email i kartica) ----
    var ivana = cilj[4];
    var ponovniUpis = await Posalji(HttpMethod.Post, "api/clanovi", tokenRecepcija, new
    {
        ime = ivana.Ime,
        prezime = ivana.Prezime,
        email = ivana.Email,
        brojKartice = ivana.BrojKartice
    });

    // ---- POSLE brisanja: šta se vidi i može li da se vrati ----
    sb.AppendLine("| Član | Istorija pre (uplate/dolasci/rez.) | DELETE | GET /clanovi/{id} posle | Istorija posle (menadžer) | Vraćanje | GET posle vraćanja |");
    sb.AppendLine("|---|---|---|---|---|---|---|");

    foreach (var c in cilj)
    {
        var vidiLista = await Posalji(HttpMethod.Get, $"api/clanovi/{c.Id}", tokenRecepcija);
        var (statusIstorije, istorijaPosle) = await GetSaStatusom<Istorija>($"api/menadzer/clanovi/{c.Id}/istorija", tokenMenadzer);
        var vracanje = await Posalji(HttpMethod.Post, $"api/menadzer/clanovi/{c.Id}/vrati", tokenMenadzer);
        var posleVracanja = await Posalji(HttpMethod.Get, $"api/clanovi/{c.Id}", tokenRecepcija);

        sb.AppendLine($"| {c.Ime} {c.Prezime} " +
                      $"| {Opis(istorijaPre[c.Id])} " +
                      $"| {S(statusBrisanja[c.Id])} " +
                      $"| {S(vidiLista)} " +
                      $"| {(istorijaPosle is null ? S(statusIstorije) : Opis(istorijaPosle))} " +
                      $"| {S(vracanje)} " +
                      $"| {S(posleVracanja)} |");
    }

    sb.AppendLine();
    sb.AppendLine($"- Joga, slobodnih mesta: pre brisanja **{jogaPre}**, posle brisanja **{jogaPosle}**");
    sb.AppendLine($"- Ponovni upis Ivane kao novog člana (isti email i kartica): **{S(ponovniUpis)}** " +
                  "(vraćanje stare Ivane je u tabeli iznad, urađeno POSLE ovog upisa)");
    sb.AppendLine();
    sb.AppendLine("| Stanje baze | Pre | Posle brisanja |");
    sb.AppendLine("|---|---|---|");
    sb.AppendLine($"| Redova u tabeli Clanovi | {stanjePre.Clanova} | {stanjePosle?.Clanova} |");
    if (stanjePre.SoftDeleteUkljucen)
    {
        sb.AppendLine($"| od toga obrisanih (IsDeleted) | {stanjePre.ObrisanihClanova} | {stanjePosle?.ObrisanihClanova} |");
    }
    sb.AppendLine($"| Uplata | {stanjePre.Uplata} | {stanjePosle?.Uplata} |");
    sb.AppendLine($"| Dolazaka | {stanjePre.Dolazaka} | {stanjePosle?.Dolazaka} |");
    sb.AppendLine($"| Rezervacija (svih) | {stanjePre.Rezervacija} | {stanjePosle?.Rezervacija} |");
    sb.AppendLine($"| Aktivnih rezervacija | {stanjePre.AktivnihRezervacija} | {stanjePosle?.AktivnihRezervacija} |");
    sb.AppendLine();

    return (sb.ToString(), verzija);
}

static string S(HttpStatusCode status) => $"{(int)status} {status}";

static string Opis(Istorija? i) => i is null ? "–" : $"{i.BrojUplata}/{i.BrojDolazaka}/{i.BrojRezervacija}";

async Task<int> SlobodnaMesta(string naziv)
{
    var treninzi = await Get<List<TreningDto>>("api/treninzi", tokenRecepcija) ?? [];
    return treninzi.Single(t => t.Naziv == naziv).SlobodnihMesta;
}

async Task<string> Prijava(string korisnickoIme, string lozinka)
{
    var odgovor = await http.PostAsJsonAsync("api/auth/login", new { korisnickoIme, lozinka });
    odgovor.EnsureSuccessStatusCode();
    var telo = await odgovor.Content.ReadFromJsonAsync<JsonElement>();
    return telo.GetProperty("token").GetString()!;
}

async Task<HttpStatusCode> Posalji(HttpMethod metod, string url, string token, object? telo = null)
{
    using var zahtev = new HttpRequestMessage(metod, url);
    zahtev.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    if (telo is not null)
    {
        zahtev.Content = JsonContent.Create(telo);
    }
    using var odgovor = await http.SendAsync(zahtev);
    return odgovor.StatusCode;
}

async Task<(HttpStatusCode Status, T? Telo)> GetSaStatusom<T>(string url, string token)
{
    using var zahtev = new HttpRequestMessage(HttpMethod.Get, url);
    zahtev.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    using var odgovor = await http.SendAsync(zahtev);
    if (!odgovor.IsSuccessStatusCode)
    {
        return (odgovor.StatusCode, default);
    }
    return (odgovor.StatusCode, await odgovor.Content.ReadFromJsonAsync<T>());
}

async Task<T?> Get<T>(string url, string token) => (await GetSaStatusom<T>(url, token)).Telo;

// Isti oblik kao DTO-ovi iz Api-ja (JSON je camelCase, ReadFromJsonAsync to podrazumeva).
// Polja kojih u odgovoru nema (npr. ObrisanihClanova u verziji A) dobijaju podrazumevanu vrednost 0.
record ClanDto(int Id, string Ime, string Prezime, string Email, string BrojKartice);
record Istorija(int BrojUplata, int BrojDolazaka, int BrojRezervacija);
record TreningDto(int Id, string Naziv, int SlobodnihMesta);
record StanjeBaze(bool SoftDeleteUkljucen, int Clanova, int ObrisanihClanova,
                  int Uplata, int Dolazaka, int Rezervacija, int AktivnihRezervacija);
