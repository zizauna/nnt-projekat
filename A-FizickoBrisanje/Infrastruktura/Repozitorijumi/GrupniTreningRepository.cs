using Domen;
using Application.Interfejsi;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Infrastruktura.Repozitorijumi
{
    public class GrupniTreningRepository:Repository<GrupniTrening>,IGrupniTreningRepository
    {
        public GrupniTreningRepository(FitnesContext context) : base(context) { }

        public Task<List<GrupniTrening>> GetSveSaRezervacijamaAsync(CancellationToken ct = default)
            => context.Treninzi
                .AsNoTracking()
                .Include(t => t.Rezervacije)
                .OrderBy(t => t.Pocetak)
                .ToListAsync(ct);

        public Task<GrupniTrening?> GetSaRezervacijamaAsync(int id, CancellationToken ct = default)
            => context.Treninzi
                .Include(t => t.Rezervacije)
                .FirstOrDefaultAsync(t => t.Id == id, ct);
    }
}
