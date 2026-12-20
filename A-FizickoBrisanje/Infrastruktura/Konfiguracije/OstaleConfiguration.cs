using Domen;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Konfiguracije;

public class UplataConfiguration : IEntityTypeConfiguration<Uplata>
{
    public void Configure(EntityTypeBuilder<Uplata> b)
    {
        b.ToTable("Uplate");
        b.Property(u => u.Iznos).HasPrecision(10, 2);
    }
}

public class DolazakConfiguration : IEntityTypeConfiguration<Dolazak>
{
    public void Configure(EntityTypeBuilder<Dolazak> b)
    {
        b.ToTable("Dolasci");
    }
}

public class GrupniTreningConfiguration : IEntityTypeConfiguration<GrupniTrening>
{
    public void Configure(EntityTypeBuilder<GrupniTrening> b)
    {
        b.ToTable("Treninzi");
        b.Property(t => t.Naziv).HasMaxLength(50).IsRequired();
    }
}
public class ZaposleniConfiguration : IEntityTypeConfiguration<Zaposleni>
{
    public void Configure(EntityTypeBuilder<Zaposleni> b)
    {
        b.Property(z => z.Ime).HasMaxLength(50);
        b.Property(z => z.Prezime).HasMaxLength(50);
    }
}