using Domen;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Konfiguracije
{
    public class ClanConfiguration : IEntityTypeConfiguration<Clan>
    {
        public void Configure(EntityTypeBuilder<Clan> b)
        {
            b.ToTable("Clanovi");
            //osnovna podesavanja
            b.Property(c => c.Ime).HasMaxLength(50).IsRequired();
            b.Property(c => c.Prezime).HasMaxLength(50).IsRequired();
            b.Property(c => c.Email).HasMaxLength(100).IsRequired();
            b.Property(c => c.BrojKartice).HasMaxLength(20).IsRequired();

            b.Property(c => c.DeletedBy).HasMaxLength(256);

            // Global query filter: svaki upit nad članovima automatski dobija WHERE IsDeleted = 0
            b.HasQueryFilter(c => !c.IsDeleted);

            // Jedinstvenost važi samo među AKTIVNIM članovima
            b.HasIndex(c => c.Email).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(c => c.BrojKartice).IsUnique().HasFilter("[IsDeleted] = 0");

            //brisanje člana briše i njegove uplate i dolaske!!!!
            b.HasMany(c => c.Uplate)
                .WithOne(u => u.Clan)
                .HasForeignKey(u => u.ClanId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(c => c.Dolasci)
                .WithOne(d => d.Clan)
                .HasForeignKey(d => d.ClanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
