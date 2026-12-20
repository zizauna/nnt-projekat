using System;
using System.Collections.Generic;
using System.Text;
using Domen;

namespace Application.Interfejsi
{
    public interface IUnitOfWork
    {
        IClanRepository Clanovi { get; }
        IRepository<Uplata> Uplate { get; }
        IRepository<Dolazak> Dolasci { get; }
        IGrupniTreningRepository Treninzi { get; }

        Task<int> SaveChangesAsync(CancellationToken ct = default);

        IStatistikaRepository Statistika { get; }
    }
}
