using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOAltaCamara : DTOAltaEquipo
    {
       
        public Sensor Sensor { get; set; }
        public string Resolucion { get; set; }
        public decimal TamanioPx { get; set; }
    }
}
