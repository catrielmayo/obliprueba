using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamo;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUListarPrestamosDeUsuario : ICUListarPrestamosDeUsuario
    {
        IRepositorioPrestamo RepoPrestamo { get; set; }
        public CUListarPrestamosDeUsuario(IRepositorioPrestamo repoPrestamo)
        {
            RepoPrestamo = repoPrestamo;
        }

        public IEnumerable<DTOListadoPrestamo> Ejecutar(int id)
        {
            IEnumerable<Prestamo> listaPrestamos = RepoPrestamo.FindAllByUserId(id);
            return MapperPrestamo.ListPrestamoToListDTOListadoPrestamo(listaPrestamos);
        }
    }
}
