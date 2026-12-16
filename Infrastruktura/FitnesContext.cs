using Domen;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastruktura
{
    public class FitnesContext : IdentityDbContext<Zaposleni>
    {
        public FitnesContext(DbContextOptions<FitnesContext> options):base(options) { }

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
