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
    public class CUAltaOcular : ICUAltaOcular
    {
        IRepositorioEquipo RepoEquipo { get; set; }
        public CUAltaOcular(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }
        public void Ejecutar(DTOAltaOcular dtoAltaOcular)
        {
            Equipo ocular = MapperEquipo.DTOAltaOcularToOcular(dtoAltaOcular);
            RepoEquipo.Add(ocular);
        }
    }
}

