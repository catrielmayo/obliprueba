using CasosDeUso.DTOs.DTOsEquipo;
using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace LogicaAplicacion.Mappers
{
    internal class MapperEquipo
    {
        public static Equipo DTOAltaTelescopioToTelescopio(DTOAltaTelescopio dtoAltaTelescopio)
        {
            if (dtoAltaTelescopio == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Telescopio()
            {
                Marca = dtoAltaTelescopio.Marca,
                Modelo = dtoAltaTelescopio.Modelo,
                Stock = dtoAltaTelescopio.Stock,
                Apertura = dtoAltaTelescopio.Apertura,
                RelacionFocal = dtoAltaTelescopio.RelacionFocal,
                DistanciaFocal = dtoAltaTelescopio.DistanciaFocal,
                Peso = dtoAltaTelescopio.Peso
            };
        }

        public static Equipo DTOAltaOcularToOcular(DTOAltaOcular dtoAltaOcular)
        {
            if (dtoAltaOcular == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Ocular()
            {
                Marca = dtoAltaOcular.Marca,
                Modelo = dtoAltaOcular.Modelo,
                Stock = dtoAltaOcular.Stock,
                Diametro = dtoAltaOcular.Diametro,
                AnguloVision = dtoAltaOcular.AnguloVision,
               
            };
        }
        public static Equipo DTOAltaCamaraToCamara(DTOAltaCamara dtoAltaCamara)
        {
            if (dtoAltaCamara == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Camara()
            {
                Marca = dtoAltaCamara.Marca,
                Modelo = dtoAltaCamara.Modelo,
                Stock = dtoAltaCamara.Stock,
                Sensor = dtoAltaCamara.Sensor,
                Resolucion = dtoAltaCamara.Resolucion,
                TamanioPx = dtoAltaCamara.TamanioPx,

            };
        }
        public static Equipo DTOAltaMonturaToMontura(DTOAltaMontura dtoAltaMontura)
        {
            if (dtoAltaMontura == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Montura()
            {
                Marca = dtoAltaMontura.Marca,
                Modelo = dtoAltaMontura.Modelo,
                Stock = dtoAltaMontura.Stock,
                TipoMontura = dtoAltaMontura.TipoMontura,
                Carga = dtoAltaMontura.Carga,
                Computarizado = dtoAltaMontura.Computarizado,

            };
        }

        public static DTOListadoEquipo EquipoToDTOListadoEquipo(Equipo equipo)
        {
            if (equipo == null) { throw new ArgumentNullException("El equipo no puede ser nulo"); }

            return new DTOListadoEquipo()
            {
                Id = equipo.Id,
                Marca = equipo.Marca,
                Modelo = equipo.Modelo,
                Tipo = equipo.GetType().Name
                
            };
        }

        public static IEnumerable<DTOListadoEquipo> ListEquipoToListDTOListadoEquipo(List<Equipo> equipos)
        {
           List<DTOListadoEquipo> dtosEquipos = new List<DTOListadoEquipo>();

            dtosEquipos = equipos.Select(e => new DTOListadoEquipo()
            {
                Id = e.Id,
                Marca = e.Marca,
                Modelo = e.Modelo,
                Tipo = e.GetType().Name
                

            }).ToList();

            return dtosEquipos;

        } 

        public static Telescopio DTOListadoEquipoToTelescopio(DTOListadoEquipo dtoEquipo)
        {
            if (dtoEquipo == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Telescopio()
            {
                Marca = dtoEquipo.Marca,
                Modelo = dtoEquipo.Modelo
            };
        }

        public static Equipo DTOListadoEquipoToCamara(DTOListadoEquipo dtoEquipo)
        {
            if (dtoEquipo == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Camara()
            {
                Marca = dtoEquipo.Marca,
                Modelo = dtoEquipo.Modelo
            };
        }

        public static Ocular DTOListadoEquipoToOcular(DTOListadoEquipo dtoEquipo)
       {
            if (dtoEquipo == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Ocular()
            {
                Marca = dtoEquipo.Marca,
                Modelo = dtoEquipo.Modelo
            };
        }

        public static Montura DTOListadoEquipoToMontura(DTOListadoEquipo dtoEquipo)
        {
            if (dtoEquipo == null)
            {

                throw new ArgumentNullException("Los datos no son correctos");
            }

            return new Montura()
            {
                Marca = dtoEquipo.Marca,
                Modelo = dtoEquipo.Modelo
            };
        }
       
       
        //public static Equipo DTOListadoEquipoToEquipo(DTOListadoEquipo dtoListadoEquipo)
        //{
        //    if (dtoListadoEquipo == null)
        //    {

        //        throw new ArgumentNullException("Los datos no son correctos");
        //    }

        //    return new Equipo()
        //    {
        //        Marca = dtoListadoEquipo.Marca,
        //        Modelo = dtoListadoEquipo.Modelo,


        //    };
        //}



    }
}
