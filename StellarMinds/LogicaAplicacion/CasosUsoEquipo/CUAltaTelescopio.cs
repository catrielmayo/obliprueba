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
    public class CUAltaTelescopio : ICUAltaTelescopio
    {
        IRepositorioEquipo RepoEquipo { get; set; }
        public CUAltaTelescopio(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }

        public void Ejecutar(DTOAltaTelescopio dtoAltaTelescopio)
        {
            Equipo telescopio = MapperEquipo.DTOAltaTelescopioToTelescopio(dtoAltaTelescopio);
            RepoEquipo.Add(telescopio);
        }
    }
}
