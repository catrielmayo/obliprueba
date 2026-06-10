using CasosDeUso.DTOs.DTOsUsuario;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUUsuario
{
    public interface ICUListarUsuarios
    {
        IEnumerable<DTOUsuarioLogueado> Ejecutar();
    }
}
