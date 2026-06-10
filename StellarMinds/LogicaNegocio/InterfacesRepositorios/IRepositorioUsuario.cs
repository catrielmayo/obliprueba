using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioUsuario : IRepository<Usuario>
    {
        IEnumerable<Usuario> FindAllConPrestamoActivo();
        Usuario FindByEmail(string nombreUser);
    }
}
