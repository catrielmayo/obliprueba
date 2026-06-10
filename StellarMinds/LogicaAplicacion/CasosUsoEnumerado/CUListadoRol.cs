using CasosDeUso.InterfacesCasosDeUso.ICURol;
using LogicaNegocio.Enumerados;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoEnumerado
{
    public class CUListadoRol : ICUListadoRol
    {
        public string[] Ejecutar()
        {
            string[] lista = Enum.GetNames(typeof(Rol));
            return lista;
        }
    }
}
