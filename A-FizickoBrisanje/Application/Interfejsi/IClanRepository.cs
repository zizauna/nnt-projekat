using System;
using System.Collections.Generic;
using System.Text;
using Domen;

namespace Application.Interfejsi
{
    public interface IClanRepository:IRepository<Clan>
    {
        Task<List<Clan>> GetAllAsync(CancellationToken ct = default);

        // clan zajedno sa rezervacijama i treninzima, treba pri brisanju
        Task<Clan?> GetSaRezervacijamaAsync(int id, CancellationToken ct = default);

        Task<bool> EmailZauzetAsync(string email, int? osimClanaId = null, CancellationToken ct = default);
        Task<bool> BrojKarticeZauzetAsync
            (string brojKartice, int? osimClanaId = null, CancellationToken ct = default);
        Task<ClanIstorija?> GetIstorijuAsync(int id, CancellationToken ct = default);
    }
}
