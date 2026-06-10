using CasosDeUso.DTOs.DTOsEquipo;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosDeUso.ICUEquipo
{
    public interface ICUAltaCamara
    {
        void Ejecutar(DTOAltaCamara dtoAltaCamara);
    }
}
