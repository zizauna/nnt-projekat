using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfejsi
{
    public interface ITokenService
    {
        string GenerisiToken(string korisnickoIme, IEnumerable<string> uloge);
    }
}
