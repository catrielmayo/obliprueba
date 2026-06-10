using CasosDeUso.DTOs.DTOsObservacion;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUObservacion
{
    public interface ICUObtenerObjetosCelestes
    {
        IEnumerable<DTOObjetoCeleste> Ejecutar();
    }
}
