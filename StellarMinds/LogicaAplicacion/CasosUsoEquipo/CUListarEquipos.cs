using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipo;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUListarEquipos: ICUListarEquipos
    {
        public IRepositorioEquipo RepoEquipo { get; set; }

        public CUListarEquipos(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }
        public IEnumerable<DTOListadoEquipo> Ejecutar()
        {
            List<Equipo> equipos = RepoEquipo.FindAll().ToList();
            return MapperEquipo.ListEquipoToListDTOListadoEquipo(equipos);
        }
}
}
