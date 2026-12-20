using System;
using System.Collections.Generic;
using System.Text;
using Domen;

namespace Application.Interfejsi
{
    public interface IStatistikaRepository
    {
        Task<StanjeBaze> GetStanjeAsync(CancellationToken ct = default);
    }
}
