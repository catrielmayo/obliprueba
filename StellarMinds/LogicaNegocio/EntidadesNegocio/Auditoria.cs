using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Auditoria
    {
public int Id { get; private set; }
        public string Tipo { get; set; }
        public int PrestamoId { get; set; }
        public DateTime Fecha { get; set; }
        public string CoordinadorUser { get; set; }
        }
}


