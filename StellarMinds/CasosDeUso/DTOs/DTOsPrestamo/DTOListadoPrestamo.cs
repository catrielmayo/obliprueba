using CasosDeUso.DTOs.DTOsEquipo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsPrestamo
{
    public class DTOListadoPrestamo
    {
        public int Id {  get; set; }
        public DateTime FechaInicio { get; set; }
        public int[] EquiposId { get; set; }
        public IEnumerable<DTOListadoEquipo> Equipos { get; set; } =
             new List<DTOListadoEquipo>();
    }
}
