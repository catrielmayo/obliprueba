
using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.DTOsEquipo
{
    public class DTOAltaCamara : DTOAltaEquipo
    {
       
        public int Sensor { get; set; }
        public string Resolucion { get; set; }
        public decimal TamañoPx { get; set; }
    }
}
