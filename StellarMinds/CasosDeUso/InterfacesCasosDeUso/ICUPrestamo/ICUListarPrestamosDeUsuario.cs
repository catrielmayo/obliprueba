using CasosDeUso.DTOs.DTOsPrestamo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamo
{
    public interface ICUListarPrestamosDeUsuario
    {
        IEnumerable<DTOListadoPrestamo> Ejecutar(int id);
    }
}
