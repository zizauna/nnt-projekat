using Domen;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Konfiguracije
{
    internal class RezervacijaConfiguration : IEntityTypeConfiguration<Rezervacija>
    {
        public void Configure(EntityTypeBuilder<Rezervacija> b)
        {
            b.ToTable("Rezervacije");

            // jedan član može biti samo jednom prijavljen na isti trening=>slozeni kljuc
            b.HasKey(r => new { r.ClanId, r.GrupniTreningId });

            // enum se čuva kao tekst ("Aktivna")...
            b.Property(r => r.Status).HasConversion<string>().HasMaxLength(30);

            b.HasOne(r => r.Clan)
                .WithMany(c => c.Rezervacije)
                .HasForeignKey(r => r.ClanId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(r => r.GrupniTrening)
                .WithMany(t => t.Rezervacije)
                .HasForeignKey(r => r.GrupniTreningId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
