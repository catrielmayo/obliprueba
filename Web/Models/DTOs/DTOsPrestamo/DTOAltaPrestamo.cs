

using DTOs.DTOsEquipo;
using DTOs.DTOsUsuario;
using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.DTOsPrestamo
{
    public class DTOAltaPrestamo
    {
        public int UsuarioId { get; set; }
        public IEnumerable<DTOUsuarioLogueado> Usuarios { get; set; } = new List<DTOUsuarioLogueado>();
        public int[] EquiposId { get; set; }
        public IEnumerable<DTOListadoEquipo> Equipos{ get; set;} = 
            new List<DTOListadoEquipo>();
}
}
