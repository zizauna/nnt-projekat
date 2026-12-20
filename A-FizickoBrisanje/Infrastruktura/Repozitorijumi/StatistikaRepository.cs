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
            => new StanjeBaze(
                Clanova: await context.Clanovi.CountAsync(ct),
                Uplata: await context.Uplate.CountAsync(ct),
                Dolazaka: await context.Dolasci.CountAsync(ct),
                Rezervacija: await context.Rezervacije.CountAsync(ct),
                AktivnihRezervacija: await context.Rezervacije.CountAsync(r => r.Status == StatusRezervacije.Aktivna, ct));
    }
}
