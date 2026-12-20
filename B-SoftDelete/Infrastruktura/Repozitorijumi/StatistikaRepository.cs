using Domen;
using Application.Interfejsi;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Repozitorijumi
{
    public class StatistikaRepository : IStatistikaRepository
    {
        private readonly FitnesContext context;

        public StatistikaRepository(FitnesContext context)
        {
            this.context = context;
        }

        public async Task<StanjeBaze> GetStanjeAsync(CancellationToken ct = default)
        {
            var sviClanovi = context.Clanovi.IgnoreQueryFilters();

            return new StanjeBaze(
                Clanova: await sviClanovi.CountAsync(ct),
                ObrisanihClanova: await sviClanovi.CountAsync(c => c.IsDeleted, ct),
                Uplata: await context.Uplate.CountAsync(ct),
                Dolazaka: await context.Dolasci.CountAsync(ct),
                Rezervacija: await context.Rezervacije.CountAsync(ct),
                AktivnihRezervacija: await context.Rezervacije.CountAsync(r => r.Status == StatusRezervacije.Aktivna, ct));
        }
    }
}
