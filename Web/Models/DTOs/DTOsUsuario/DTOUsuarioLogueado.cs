using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.DTOsUsuario
{
    public class DTOUsuarioLogueado
    {
        public int Id {get; set; } 

        public string NombreUser { get; set; }

        public string Token { get; set; }
        public string Rol { get; set; }

    }
}
