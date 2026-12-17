using System;
using System.Collections.Generic;
using System.Text;

namespace Domen.Interfejsi
{
    public interface IStatistikaRepository
    {
        Task<StanjeBaze> GetStanjeAsync(CancellationToken ct = default);
    }
}
