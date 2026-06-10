using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.ModelosIA
{
    public class DatosEvaluacionIA
    {
        // Telescopio
        public double? TelescopioApertura { get; set; }
        public double? TelescopioDistanciaFocal { get; set; }
        public string TelescopioRelacionFocal { get; set; }

        // Cámara
        public Sensor CamaraSensor { get; set; }
        public string CamaraResolucion { get; set; }
        public decimal? CamaraTamanioPixel { get; set; }

        // Ocular
        public double? OcularDiametro { get; set; }
        public double? OcularCampoVisual { get; set; }

        // Objeto celeste
        public string ObjetoNombre { get; set; }
        public string ObjetoTipo { get; set; }

        // Tipo de observación
        public bool EsAstrofotografia { get; set; }
    }
}
