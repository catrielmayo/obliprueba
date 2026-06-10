using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Camara : Equipo
    {
        public Sensor Sensor { get; set; }
        public string Resolucion { get; set; }
        public decimal TamanioPx { get; set; }
        public Camara() : base()
        {
        }
    }
}
