using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Observacion
    {
        public int Id { get; set; }
        public Prestamo Prestamo { get; set; }
        public DateTime FechaObservacion { get; set; }
        public ObjetoCeleste ObjetoCeleste { get; set; }
        public string Indicador { get; set; }
        public string Motivo { get; set; }

        public void Validar()
        {
            throw new NotImplementedException();
        }
    }
}
