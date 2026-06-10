using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.InterfacesCasosDeUso.ICUObservacion;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.InterfacesServicios;
using LogicaNegocio.ModelosIA;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoObservacion
{
    public class CUAltaObservacion : ICUAltaObservacion
    {
        IRepositorioObservacion RepoObservacion { get; set; }
        IRepositorioPrestamo RepoPrestamo { get; set; }
        IServicioEvaluacionIA ServicioIA { get; set; }

        public CUAltaObservacion(IRepositorioObservacion repositorioObservacion,
                                 IRepositorioPrestamo repositorioPrestamo,
                                 IServicioEvaluacionIA servicioIA)
        {
            RepoObservacion = repositorioObservacion;
            RepoPrestamo = repositorioPrestamo;
            ServicioIA = servicioIA;
        }

        public void Ejecutar(DTOObservacion dtoObservacion)
        {
            Prestamo prestamo = RepoPrestamo.FindById(dtoObservacion.PrestamoId);
            ObjetoCeleste objeto = RepoObservacion.GetObjetoCelesteById(dtoObservacion.ObjetoCelesteId);

            if (prestamo.Devuelto)
            {
                throw new Exception("El préstamo no está EN PRÉSTAMO (ya fue devuelto).");
            }
            if (dtoObservacion.FechaObservacion < prestamo.FechaInicio)
            {
                throw new Exception("La fecha de observación es anterior al inicio del préstamo.");
            }
            if (prestamo.FechaFin.HasValue && dtoObservacion.FechaObservacion > prestamo.FechaFin.Value)
            {
                throw new Exception("La fecha de observación es posterior al fin del préstamo.");
            }

            DatosEvaluacionIA datos = MapperObservacion.ArmarDatosEvaluacion(prestamo, objeto);
            ResultadoEvaluacion resultado = ServicioIA.Evaluar(datos);

            Observacion obs = MapperObservacion.DTOObservacionToObservacion(dtoObservacion, prestamo, objeto, resultado);
            RepoObservacion.Add(obs);
        }
    }
}
