using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Telescopio: Equipo
    {
        public int Apertura { get; set; }
        public string RelacionFocal { get; set; }
        public int DistanciaFocal { get; set; }
        public int Peso { get; set; }
        public Telescopio() : base()
        {
        }
    }
}
