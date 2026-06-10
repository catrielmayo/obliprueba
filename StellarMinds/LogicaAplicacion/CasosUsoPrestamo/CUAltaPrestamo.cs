using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamo;
using LogicaAplicacion.CasosUsoAuditoria;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUAltaPrestamo : ICUAltaPrestamo
    {
        public IRepositorioEquipo RepoEquipo { get; set; }
        public IRepositorioPrestamo RepoPrestamo { get; set; }
        public IRepositorioUsuario RepoUsuario { get; set; }

        public CUAltaPrestamo(IRepositorioPrestamo repoPrestamo, IRepositorioEquipo repoEquipo, IRepositorioUsuario repoUsuario)
        {
            RepoPrestamo = repoPrestamo;
            RepoEquipo = repoEquipo;
            RepoUsuario = repoUsuario;
        }

        public int Ejecutar(DTOAltaPrestamo dtoAltaPrestamo)
        {
            //VALIDAR

            List<Equipo> listaEquipos = new List<Equipo>();
            foreach (var i in dtoAltaPrestamo.EquiposId)
            {
                listaEquipos.Add(RepoEquipo.FindById(i));
            }

            Usuario usuario = RepoUsuario.FindById(dtoAltaPrestamo.UsuarioId);

            Prestamo prestamo = MapperPrestamo.DTOAltaPrestamoTOPrestamo(dtoAltaPrestamo, listaEquipos, usuario);
            RepoPrestamo.Add(prestamo);

            return prestamo.Id;
        }
    }
}


