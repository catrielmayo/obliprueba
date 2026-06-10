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
    public class CUEditarEquipo : ICUEditarEquipo
    {

        IRepositorioEquipo RepoEquipo { get; set; }

        public CUEditarEquipo(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }
        public void Ejecutar(int id, DTOListadoEquipo dtoEquipo)
        {
          

            if (dtoEquipo.Tipo == "Telescopio") {
                Telescopio equipo = MapperEquipo.DTOListadoEquipoToTelescopio(dtoEquipo);
                RepoEquipo.Update(id,equipo);
            }
            else if (dtoEquipo.Tipo == "Camara")
            {
                Equipo equipo = MapperEquipo.DTOListadoEquipoToCamara(dtoEquipo);
                RepoEquipo.Update(id, equipo);
            }
            else if (dtoEquipo.Tipo == "Ocular")
            {
                Equipo equipo = MapperEquipo.DTOListadoEquipoToOcular(dtoEquipo);
                RepoEquipo.Update(id, equipo);
            }
            else if (dtoEquipo.Tipo == "Montura")
            {
                Equipo equipo = MapperEquipo.DTOListadoEquipoToMontura(dtoEquipo);
                RepoEquipo.Update(id, equipo);
            }

            
        }

    }
}