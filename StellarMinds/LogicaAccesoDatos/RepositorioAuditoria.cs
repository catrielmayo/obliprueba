using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAccesoDatos
{
    public class RepositorioAuditoria : IRepositorioAuditoria
    {
        public StellarMindsContexto Contexto { get; set; }
        public RepositorioAuditoria(StellarMindsContexto contexto)
        {
            Contexto = contexto;
        }

        public void Add(Auditoria item)
        {
            Contexto.Auditorias.Add(item);
            Contexto.SaveChanges();
        }

        public void Update(int id, Auditoria item)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Auditoria> FindAll()
        {
            throw new NotImplementedException();
        }

        public Auditoria FindById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
