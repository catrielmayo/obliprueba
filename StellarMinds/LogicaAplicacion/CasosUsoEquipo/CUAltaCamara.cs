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
    public class CUAltaCamara : ICUAltaCamara
    {
        IRepositorioEquipo RepoEquipo { get; set; }
        public CUAltaCamara(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }
        public void Ejecutar(DTOAltaCamara dtoAltaCamara)
        {
            Equipo camara = MapperEquipo.DTOAltaCamaraToCamara(dtoAltaCamara);
            RepoEquipo.Add(camara);
        }
    }
}
