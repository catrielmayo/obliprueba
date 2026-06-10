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


    public class CUListarUsuarioConPrestamoActivo : ICUListarUsuarioConPrestamoActivo
    {
        public IRepositorioPrestamo RepoPrestamo { get; set; }

        public CUListarUsuarioConPrestamoActivo(IRepositorioPrestamo repoPrestamo)
        {
            RepoPrestamo = repoPrestamo;
        }

        public IEnumerable<DTOUsuarioLogueado> Ejecutar()
        {
                  IEnumerable<Usuario> listaUsers = RepoPrestamo.FindAllConPrestamoActivo();
            return MapperUsuario.ListUsuarioToDTOUsuarioLogueado(listaUsers);
        }

         
    }


}

