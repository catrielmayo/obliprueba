using LogicaNegocio.ModelosIA;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesServicios
{
    public interface IServicioEvaluacionIA
    {
        ResultadoEvaluacion Evaluar(DatosEvaluacionIA datos);
    }
}
