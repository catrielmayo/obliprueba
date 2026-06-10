using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.InterfacesCasosDeUso.ICUObservacion;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoObservacion
{
    public class CUObtenerObjetosCelestes : ICUObtenerObjetosCelestes
    {

        IRepositorioObservacion RepoObservacion { get; set; }
        public CUObtenerObjetosCelestes(IRepositorioObservacion repositorioObservacion)
        {
            RepoObservacion = repositorioObservacion;
        }

        public IEnumerable<DTOObjetoCeleste> Ejecutar()
        {
            IEnumerable<ObjetoCeleste> objetos = RepoObservacion.GetObjetosCelestes();
            return MapperObservacion.ListObjetoCelesteToListDTOObjetoCeleste(objetos);
        }
    }
}
