using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditoria;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoAuditoria    
{
    public class CURegistroAuditoria : ICURegistroAuditoria
    {
        public IRepositorioAuditoria RepoAuditoria { get; set; }
        public CURegistroAuditoria(IRepositorioAuditoria repoAuditoria)
        {
            RepoAuditoria = repoAuditoria;
        }

        public void Ejecutar(DTOAuditoria dtoAuditoria)
        {
            Auditoria auditoria = MapperAuditoria.DTOAuditoriaTOAuditoria(dtoAuditoria);
            RepoAuditoria.Add(auditoria);


        }
    }

}
