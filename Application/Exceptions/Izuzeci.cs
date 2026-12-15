using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions;

// 404
public class NijePronadjenoException(string poruka) : Exception(poruka);

// 409 – sukob sa postojećim podacima (email je zauzet itd)
public class KonfliktException(string poruka) : Exception(poruka);

/// 400 – narušeno poslovno pravilo (istekla članarina)
public class PoslovnoPraviloException(string poruka) : Exception(poruka);