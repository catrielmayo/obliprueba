using CasosDeUso.DTOs.DTOsUsuario;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.Mappers
{
    public class MapperUsuario
    {
        public static DTOUsuarioLogueado UsuarioToDTOUsuarioLogueado(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new DTOUsuarioLogueado()
            {
                Id = usuario.Id,
                NombreUser = usuario.NombreUser,
                Rol = usuario.Rol.ToString()
            };
        }
        public static Usuario DTOAltaUsuarioTOUsuario(DTOAltaUsuario dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Usuario()
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                NombreUser = dto.NombreUser,
                Pass = dto.Pass,
                Rol = dto.Rol
            };
            
        }

      public static IEnumerable<DTOUsuarioLogueado> ListUsuarioToDTOUsuarioLogueado(IEnumerable<Usuario> usuarios)
        {

      List<DTOUsuarioLogueado> lista = new List<DTOUsuarioLogueado>();
    foreach (Usuario usuario in usuarios)
    {
        lista.Add(UsuarioToDTOUsuarioLogueado(usuario));
    }
    return lista;
}
    }
}

