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
    public class CUListarPrestamosUsuarioLogueado : ICUListarPrestamosUsuarioLogueado
    {

        IRepositorioPrestamo RepoPrestamo { get; set; }
        public CUListarPrestamosUsuarioLogueado(IRepositorioPrestamo repoPrestamo)
        {
            RepoPrestamo = repoPrestamo;
        }

        public IEnumerable<DTOListadoPrestamo> Ejecutar(string NombreUser)
        {
            IEnumerable<Prestamo> listaPrestamos = RepoPrestamo.FindAllByNombreUser(NombreUser);
            return MapperPrestamo.ListPrestamoToListDTOListadoPrestamo(listaPrestamos);
        }

    }
}



