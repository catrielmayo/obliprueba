using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOAltaOcular : DTOAltaEquipo
    {
        public int Diametro { get; set; }
        public int AnguloVision { get; set; }
    }
}
