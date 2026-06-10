using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class ObjetoCeleste
    {
        public int Id { get; private set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public decimal MagnitudAparente { get; set; }
    }
}
