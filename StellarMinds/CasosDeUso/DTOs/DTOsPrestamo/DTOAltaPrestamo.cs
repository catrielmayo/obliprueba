using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.DTOs.DTOsUsuario;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsPrestamo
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
