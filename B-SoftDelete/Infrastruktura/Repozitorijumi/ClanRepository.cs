using Domen;
using Application.Interfejsi;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Repozitorijumi
{
    public class ClanRepository : Repository<Clan>, IClanRepository
    {
        public ClanRepository(FitnesContext context) : base(context) { }

        public override Task<Clan?> GetByIdAsync(int id, CancellationToken ct = default)
            => context.Clanovi.FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<List<Clan>> GetAllAsync(CancellationToken ct = default)
            => context.Clanovi
                .AsNoTracking()
                .OrderBy(c => c.Prezime).ThenBy(c => c.Ime)
                .ToListAsync(ct);

        public Task<Clan?> GetSaRezervacijamaAsync(int id, CancellationToken ct = default)
            => context.Clanovi
                .Include(c => c.Rezervacije)
                    .ThenInclude(r => r.GrupniTrening)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<bool> EmailZauzetAsync(string email, int? osimClanaId = null, CancellationToken ct = default)
            => context.Clanovi.AnyAsync(c => c.Email == email && c.Id != osimClanaId, ct);

        public Task<bool> BrojKarticeZauzetAsync(string brojKartice, int? osimClanaId = null, CancellationToken ct = default)
            => context.Clanovi.AnyAsync(c => c.BrojKartice == brojKartice && c.Id != osimClanaId, ct);

        public Task<ClanIstorija?> GetIstorijuAsync(int id, CancellationToken ct = default)
    => context.Clanovi
        .IgnoreQueryFilters()
        .Where(c => c.Id == id)
        .Select(c => new ClanIstorija(
            c.Id,
            c.Ime + " " + c.Prezime,
            c.Uplate.Count,
            c.Uplate.Sum(u => (decimal?)u.Iznos) ?? 0,
            c.Dolasci.Count,
            c.Rezervacije.Count))
        .FirstOrDefaultAsync(ct);

        public Task<Clan?> GetUkljucujuciObrisaneAsync(int id, CancellationToken ct = default)
    => context.Clanovi
        .IgnoreQueryFilters()
        .FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<List<Clan>> GetObrisaneAsync(CancellationToken ct = default)
            => context.Clanovi
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(c => c.IsDeleted)
                .OrderByDescending(c => c.DeletedAt)
                .ToListAsync(ct);
    }
}
