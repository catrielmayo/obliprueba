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
    public class CUAltaMontura : ICUAltaMontura
    {
        IRepositorioEquipo RepoEquipo { get; set; }
        public CUAltaMontura(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }
        public void Ejecutar(DTOAltaMontura dtoAltaMontura)
        {
            Equipo montura = MapperEquipo.DTOAltaMonturaToMontura(dtoAltaMontura);
            RepoEquipo.Add(montura);
        }
    }
}
