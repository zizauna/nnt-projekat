using Domen;
using Domen.Interfejsi;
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
    }
}
