using Domen;
using Application.Interfejsi;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Repozitorijumi
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly FitnesContext context;

        public UnitOfWork(FitnesContext context)
        {
            this.context = context;
            Clanovi = new ClanRepository(context);
            Uplate = new Repository<Uplata>(context);
            Dolasci = new Repository<Dolazak>(context);
            Treninzi = new GrupniTreningRepository(context);
            Statistika = new StatistikaRepository(context);
        }

        public IClanRepository Clanovi { get; }
        public IRepository<Uplata> Uplate { get; }
        public IRepository<Dolazak> Dolasci { get; }
        public IGrupniTreningRepository Treninzi { get; }
        public IStatistikaRepository Statistika { get; }
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
    }
}
