using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.DTOs.DTOsUsuario
{
    public class DTOAltaUsuario
    {
        public string Nombre { get; set; }
        public string Direccion {  get; set; }
        public string NombreUser { get; set; }
        public string Pass {  get; set; }
        public Rol Rol { get; set; }
    }
}
