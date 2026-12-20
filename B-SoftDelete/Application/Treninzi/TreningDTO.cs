using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Treninzi
{
    public record TreningDTO(int Id, string Naziv, DateTime Pocetak, int Kapacitet, int SlobodnihMesta);
}
