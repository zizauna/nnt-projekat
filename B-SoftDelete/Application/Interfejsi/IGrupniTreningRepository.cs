using System;
using System.Collections.Generic;
using System.Text;
using Domen;

namespace Application.Interfejsi
{
    public interface IGrupniTreningRepository:IRepository<GrupniTrening>
    {
        Task<List<GrupniTrening>> GetSveSaRezervacijamaAsync(CancellationToken ct = default);
        Task<GrupniTrening?> GetSaRezervacijamaAsync(int id, CancellationToken ct = default);
    }
}
