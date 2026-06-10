
using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.DTOsEquipo
{
    public class DTOAltaMontura : DTOAltaEquipo
    {
        public int TipoMontura { get; set; }
        public int Carga { get; set; }
        public bool Computarizado { get; set; }
        public IEnumerable<string> TiposMontura { get; set; } = new List<string>();

    }
}
