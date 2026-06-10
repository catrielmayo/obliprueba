using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.DTOs.DTOsPrestamo;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.Mappers
{
    public class MapperPrestamo
    {
        public static Prestamo DTOAltaPrestamoTOPrestamo(DTOAltaPrestamo dtoAltaPrestamo, List<Equipo> listaEquipos, Usuario usuario)
        {
            if (dtoAltaPrestamo == null)
            {
                throw new ArgumentNullException(nameof(dtoAltaPrestamo));
            }

            return new Prestamo()
            {
                Usuario = usuario,
                FechaInicio = DateTime.Now,
                Equipos = listaEquipos
            };
        }


        public static IEnumerable<DTOListadoPrestamo> ListPrestamoToListDTOListadoPrestamo(IEnumerable<Prestamo> listaPrestamos)
        {
            List<DTOListadoPrestamo> dtosPrestamos = new List<DTOListadoPrestamo>();

            dtosPrestamos = listaPrestamos.Select(p => new DTOListadoPrestamo()
            {
                Id = p.Id,
               Equipos = p.Equipos.Select(e => new DTOListadoEquipo()
               {
                   Id = e.Id,
                  Marca =  e.Marca,
                  Modelo =  e.Modelo
               }).ToList() ,
               FechaInicio = p.FechaInicio


            }).ToList();

            return dtosPrestamos;
        }
    }
}
