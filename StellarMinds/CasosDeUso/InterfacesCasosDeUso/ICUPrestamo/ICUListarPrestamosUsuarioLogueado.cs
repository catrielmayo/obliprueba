using CasosDeUso.DTOs.DTOsPrestamo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUPrestamo
{
    public interface ICUListarPrestamosUsuarioLogueado
    {
        IEnumerable<DTOListadoPrestamo> Ejecutar(string NombreUser);
    }
}
