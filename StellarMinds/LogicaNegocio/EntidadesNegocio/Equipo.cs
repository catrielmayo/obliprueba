using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public abstract class Equipo
    {
        public int Id { get; private set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Stock { get; set; }
       // public string Discriminator { get; set; }

        //public abstract string ObtenerEquipo();
        

       
    }
}
