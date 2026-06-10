using CasosDeUso.DTOs.DTOsPrestamo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsObservacion
{
    public class DTOObservacion
    {
        public int Id { get; private set; }
        
        public DateTime FechaObservacion { get; set; }
        public int PrestamoId { get; set; }
        public int ObjetoCelesteId { get; set; }

    }
}
