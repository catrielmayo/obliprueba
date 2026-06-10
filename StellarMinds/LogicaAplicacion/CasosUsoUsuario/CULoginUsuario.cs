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
    public class CULoginUsuario : ICULoginUsuario
    {
        public IRepositorioUsuario RepoUsuario { get; set; }
        public CULoginUsuario(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public DTOUsuarioLogueado Ejecutar(DTOLoginUsuario dtoLogin)
        {

            Usuario usuario = RepoUsuario.FindByEmail(dtoLogin.NombreUser);

            if (usuario == null) {
                throw new Exception("Usuario o contraseña incorrectos");
            }

            if (usuario.Pass != dtoLogin.Pass) {
                throw new Exception("Usuario o contraseña incorrectos");
            }

            return MapperUsuario.UsuarioToDTOUsuarioLogueado(usuario) ;

        }


    }
}
