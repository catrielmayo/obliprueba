using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Prestamo
    {
        public int Id { get; private set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool Devuelto { get; set; }
        public Usuario Usuario { get; set; }
        public List<Equipo> Equipos
        {
            get; set;
        }

        public void Validar()
        {
            Telescopio telescopio = null;
            Montura montura = null;
            Camara camara = null;
            Ocular ocular = null;

            foreach (Equipo e in Equipos)
            {
                if (e.Stock <= 0)
                    throw new Exception("No hay stock disponible para: " + e.Marca + " " + e.Modelo);

                if (e.GetType().Name == "Telescopio")
                {
                    if (telescopio != null)
                    {
                        throw new Exception("Solo se puede solicitar un telescopio.");
                    }
                    telescopio = e as Telescopio;
                }
                else if (e.GetType().Name == "Montura")
                {
                    if (montura != null)
                    {
                        throw new Exception("Solo se puede solicitar una montura.");
                    }
                    montura = e as Montura;
                }
                else if (e.GetType().Name == "Camara")
                {
                    if (camara != null)
                    {
                        throw new Exception("Solo se puede solicitar una cámara.");
                    }
                    camara = e as Camara;
                }
                else if (e.GetType().Name == "Ocular")
                {
                    if (ocular != null)
                    {
                        throw new Exception("Solo se puede solicitar un ocular.");
                    }
                    ocular = e as Ocular;
                }
            }

            if (telescopio == null || montura == null)
            {
                throw new Exception("El préstamo debe incluir un telescopio y una montura.");
            }

            if (camara == null && ocular == null)
            {
                throw new Exception("Debe incluirse al menos una cámara o un ocular.");
            }

            if (montura.Carga < telescopio.Peso)
            {
                throw new Exception("La montura no soporta el peso del telescopio.");
            }

            if (camara != null && montura.TipoMontura != TipoMontura.Ecuatorial && montura.TipoMontura != TipoMontura.Hibrida)
            {
                throw new Exception("Para astrofotografía la montura debe ser ecuatorial o híbrida.");
            }
        }
    }
}


