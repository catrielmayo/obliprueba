using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuario;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoUsuario
{
    public class CUAltaUsuario : ICUAltaUsuario
    {
        public IRepositorioUsuario RepoUsuario { get; set; }
        public CUAltaUsuario(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }
        public void Ejecutar(DTOAltaUsuario dtoAltaUsuario)
        {
            //VALIDAR
            Usuario user = MapperUsuario.DTOAltaUsuarioTOUsuario(dtoAltaUsuario);
            RepoUsuario.Add(user);        }
    }
}
