using CasosDeUso.DTOs.DTOsUsuario;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUUsuario
{
    public interface ICULoginUsuario
    {
        DTOUsuarioLogueado Ejecutar(DTOLoginUsuario dtoLogin);
    }
}
