using CasosDeUso.DTOs.DTOsAuditoria;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.Mappers
{
    public class MapperAuditoria
    {
        public static Auditoria DTOAuditoriaTOAuditoria(DTOAuditoria dtoAuditoria)
        {
            if (dtoAuditoria == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Auditoria()
            {
                 Tipo = dtoAuditoria.Tipo,
                 PrestamoId = dtoAuditoria.PrestamoId,
                 CoordinadorUser = dtoAuditoria.CoordinadorUser,
                 Fecha = dtoAuditoria.Fecha
                 
            };
        }
    }
}
