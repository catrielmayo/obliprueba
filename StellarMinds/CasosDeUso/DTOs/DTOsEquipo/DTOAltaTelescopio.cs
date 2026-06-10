using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOAltaTelescopio : DTOAltaEquipo
    {
        public int Apertura { get; set; }
        public string RelacionFocal { get; set; }
        public int DistanciaFocal { get; set; }
        public int Peso { get; set; }
    }
}
