using System;
using System.Collections.Generic;
using System.Text;

namespace Domen.Interfejsi
{

    /// Entitet koji se ne briše fizički, već se samo označava kao obrisan.
    public interface ISoftDelete
    {
        bool IsDeleted { get; set; }
        DateTime? DeletedAt { get; set; }
        string? DeletedBy { get; set; }
    }
}
