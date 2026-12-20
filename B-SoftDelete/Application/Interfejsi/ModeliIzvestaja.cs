using System;
using System.Collections.Generic;
using System.Text;
using Domen;

namespace Application.Interfejsi;

public record ClanIstorija(int ClanId, string ImePrezime, int BrojUplata, decimal UkupnoUplaceno, int BrojDolazaka, int BrojRezervacija);

public record StanjeBaze(int Clanova, int ObrisanihClanova, int Uplata, int Dolazaka, int Rezervacija, int AktivnihRezervacija);

