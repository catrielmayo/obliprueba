using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAccesoDatos
{
    public class RepositorioObservacion : IRepositorioObservacion
    {
        public StellarMindsContexto Contexto { get; set; }
        public RepositorioObservacion(StellarMindsContexto contexto)
        {
            Contexto = contexto;
        }
        public void Add(Observacion ob)
        {
            ob.Validar();
            Contexto.Observaciones.Add(ob);
            Contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Observacion> FindAll()
        {
            throw new NotImplementedException();
        }

        public Observacion FindById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Observacion item)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ObjetoCeleste> GetObjetosCelestes()
        {
            return Contexto.ObjetosCelestes;

        }
        public ObjetoCeleste GetObjetoCelesteById(int id)
        {
            return Contexto.ObjetosCelestes.Where(o => o.Id == id).SingleOrDefault();
        }
    }
}
