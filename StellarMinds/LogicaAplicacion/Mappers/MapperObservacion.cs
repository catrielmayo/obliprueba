using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.DTOs.DTOsPrestamo;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.ModelosIA;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.Mappers
{
    public class MapperObservacion
    {
        public static Observacion DTOObservacionToObservacion(DTOObservacion dto, Prestamo prestamo,
                                                      ObjetoCeleste objeto, ResultadoEvaluacion resultado)
        {
            return new Observacion()
            {
                FechaObservacion = dto.FechaObservacion,
                Prestamo = prestamo,
                ObjetoCeleste = objeto,
                Indicador = resultado.Indicador,
                Motivo = resultado.Motivo
            };
        }

        public static IEnumerable<DTOObjetoCeleste> ListObjetoCelesteToListDTOObjetoCeleste(IEnumerable<ObjetoCeleste> objetos)
        {
            List<DTOObjetoCeleste> dtosObjetosCelestes = new List<DTOObjetoCeleste>();

            dtosObjetosCelestes = objetos.Select(e => new DTOObjetoCeleste()
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Tipo = e.Tipo,
                MagnitudAparente = e.MagnitudAparente


            }).ToList();

            return dtosObjetosCelestes;


        }
        public static Observacion DTOAltaObservacionToObservacion(DTOObservacion dto, Prestamo prestamo,
                                                          ObjetoCeleste objeto, ResultadoEvaluacion resultado)
        {
            return new Observacion()
            {
                FechaObservacion = dto.FechaObservacion,
                Prestamo = prestamo,
                ObjetoCeleste = objeto,
                Indicador = resultado.Indicador,
                Motivo = resultado.Motivo
            };
        }
        public static DatosEvaluacionIA ArmarDatosEvaluacion(Prestamo prestamo, ObjetoCeleste objeto)
        {
            DatosEvaluacionIA datos = new DatosEvaluacionIA();

            datos.ObjetoNombre = objeto.Nombre;
            datos.ObjetoTipo = objeto.Tipo;

            foreach (Equipo equipo in prestamo.Equipos)
            {
                if (equipo is Telescopio telescopio)
                {
                    datos.TelescopioApertura = telescopio.Apertura;
                    datos.TelescopioDistanciaFocal = telescopio.DistanciaFocal;
                    datos.TelescopioRelacionFocal = telescopio.RelacionFocal;
                }
                else if (equipo is Camara camara)
                {
                    datos.CamaraSensor = camara.Sensor;
                    datos.CamaraResolucion = camara.Resolucion;
                    datos.CamaraTamanioPixel = camara.TamanioPx;
                    datos.EsAstrofotografia = true;   // si hay cámara → astrofotografía
                }
                else if (equipo is Ocular ocular)
                {
                    datos.OcularDiametro = ocular.Diametro;
                    datos.OcularCampoVisual = ocular.AnguloVision;
                }
            }

            return datos;
        }


    }
}
