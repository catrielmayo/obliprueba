using CasosDeUso.InterfacesCasosDeUso.ICUPrestamo;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoPrestamo
{
    public class CUDevolucionPrestamo : ICUDevolucionPrestamo
    {
        IRepositorioPrestamo RepoPrestamo { get; set; }
        public CUDevolucionPrestamo(IRepositorioPrestamo repoPrestamo)
        {
            RepoPrestamo = repoPrestamo;
        }

        public void Ejecutar(int id)
        {

            RepoPrestamo.Devolver(id);
           
        }
    }
}
