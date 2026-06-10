using CasosDeUso.DTOs.DTOsEquipo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipo
{
    public interface ICUAltaMontura
    {
        void Ejecutar(DTOAltaMontura dtoAltaMontura);
    }
}
