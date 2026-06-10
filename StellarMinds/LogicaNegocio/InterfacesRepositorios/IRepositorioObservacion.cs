using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioObservacion : IRepository<Observacion>
    {
        IEnumerable<ObjetoCeleste> GetObjetosCelestes();
        public ObjetoCeleste GetObjetoCelesteById(int id);
        
    }
}
