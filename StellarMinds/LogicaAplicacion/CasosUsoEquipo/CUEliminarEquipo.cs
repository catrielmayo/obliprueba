using CasosDeUso.InterfacesCasosDeUso.ICUEquipo;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUsoEquipo
{
    public class CUEliminarEquipo : ICUEliminarEquipo
    {
        IRepositorioEquipo RepoEquipo { get; set; }
        public CUEliminarEquipo(IRepositorioEquipo repoEquipo)
        {
            RepoEquipo = repoEquipo;
        }
        public void Ejecutar(int id)
        {
            if (id > 0)
            {
                RepoEquipo.Delete(id);
            }
            else
            {
                throw new Exception("El ID del equipo no es válido.");
            }
            
        }
    }
}
