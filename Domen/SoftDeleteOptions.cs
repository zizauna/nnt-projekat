using System;
using System.Collections.Generic;
using System.Text;

namespace Domen
{
    public class SoftDeleteOptions
    {
        public const string Sekcija = "SoftDelete";

        /// false = verzija A (fizičko brisanje), true = verzija B (soft delete)
        public bool Ukljucen { get; set; }


        /// Posle koliko vremena se obrisani član trajno briše (format dani.sati:minuti:sekunde)
        public TimeSpan TrajnoObrisiPosle { get; set; } = TimeSpan.FromDays(30);

        /// Koliko često servis proverava da li ima šta da obriše
        public TimeSpan ProveraSvakih { get; set; } = TimeSpan.FromHours(1);
    }
}
