using Domen;
using Domen.Interfejsi;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Interceptori
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        private readonly IOptions<SoftDeleteOptions> options;
        private readonly ITrenutniKorisnik trenutniKorisnik;

        public SoftDeleteInterceptor(IOptions<SoftDeleteOptions> options, ITrenutniKorisnik trenutniKorisnik)
        {
            this.options = options;
            this.trenutniKorisnik = trenutniKorisnik;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            PretvoriBrisanjeUIzmenu(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            PretvoriBrisanjeUIzmenu(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void PretvoriBrisanjeUIzmenu(DbContext? context)
        {
            // Verzija A: ne radi ništa, brisanje ostaje fizičko
            if (context is null || !options.Value.Ukljucen)
            {
                return;
            }

            var obrisani = context.ChangeTracker
                .Entries<ISoftDelete>()
                .Where(e => e.State == EntityState.Deleted)
                .ToList(); // ToList jer menjamo stanje tokom prolaska

            foreach (var entry in obrisani)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = DateTime.UtcNow;
                entry.Entity.DeletedBy = trenutniKorisnik.KorisnickoIme;
            }
        }
    }
}