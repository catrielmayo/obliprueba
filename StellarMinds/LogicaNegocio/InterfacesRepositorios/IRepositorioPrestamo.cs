using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioPrestamo : IRepository<Prestamo>
    {
        IEnumerable<Usuario> FindAllConPrestamoActivo();
        void Devolver(int id);
        IEnumerable<Prestamo> FindAllByUserId(int id);
        IEnumerable<Prestamo> FindAllByNombreUser(string nombreUser);

    }
}
