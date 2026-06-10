using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsAuditoria
{
    public class DTOAuditoria
    {
        public string Tipo { get; set; }
        public int PrestamoId { get; set; }
        public DateTime Fecha { get; set; }
        public string CoordinadorUser { get; set;}
    }
}
