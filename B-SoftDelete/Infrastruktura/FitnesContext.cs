using Domen;
using Application.Interfejsi;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Options;

namespace Infrastruktura
{
    public class FitnesContext : IdentityDbContext<Zaposleni>
    {
        public FitnesContext(DbContextOptions<FitnesContext> options, IOptions<SoftDeleteOptions> softDelete) :base(options) {
            // Verzija B: EF po defaultu ODMAH označi za brisanje i sve učitane zavisne redove
            // (rezervacije), pre nego što interceptor stigne da DELETE pretvori u UPDATE.
            if (softDelete.Value.Ukljucen)
            {
                ChangeTracker.CascadeDeleteTiming = CascadeTiming.Never;
            }

        }

        public DbSet<Clan> Clanovi => Set<Clan>();
        public DbSet<Uplata> Uplate => Set<Uplata>();
        public DbSet<Dolazak> Dolasci => Set<Dolazak>();
        public DbSet<GrupniTrening> Treninzi => Set<GrupniTrening>();
        public DbSet<Rezervacija> Rezervacije => Set<Rezervacija>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitnesContext).Assembly);
        }
    }
}
