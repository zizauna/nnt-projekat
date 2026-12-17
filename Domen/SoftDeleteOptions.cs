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
    }
}
