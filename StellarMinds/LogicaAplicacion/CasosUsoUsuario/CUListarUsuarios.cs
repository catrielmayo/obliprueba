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
    public class CUListarUsuarios : ICUListarUsuarios
    {

        public IRepositorioUsuario RepoUsuario { get; set; }

        public CUListarUsuarios(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public IEnumerable<DTOUsuarioLogueado> Ejecutar()
        {
            IEnumerable<Usuario> listaUsers = RepoUsuario.FindAll();
            return MapperUsuario.ListUsuarioToDTOUsuarioLogueado(listaUsers);
        }
    }
}

