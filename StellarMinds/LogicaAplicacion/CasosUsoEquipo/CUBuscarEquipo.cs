using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipo;
using ExcepcionesPropias;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUBuscarEquipo : ICUBuscarEquipo
    {

        IRepositorioEquipo RepoEquipo { get; set; }
        public CUBuscarEquipo(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }

        public DTOListadoEquipo Ejecutar(int id)
        {
            if(id <= 0)
            {
                throw new DatosInvalidosException("El id del equipo debe ser un número positivo.");
            }
            Equipo equipo = RepoEquipo.FindById(id);

            if(equipo == null)
            {
                throw new DatosInvalidosException($"No se encontró ningún equipo con el id {id}.");
            }

            return MapperEquipo.EquipoToDTOListadoEquipo(equipo);


        }
    }
}
