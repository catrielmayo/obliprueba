using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsEquipo
{
    public class DTOAltaMontura : DTOAltaEquipo
    {
        public TipoMontura TipoMontura { get; set; }
        public int Carga { get; set; }
        public bool Computarizado { get; set; }
    }
}
