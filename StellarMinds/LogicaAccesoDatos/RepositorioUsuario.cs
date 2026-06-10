using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAccesoDatos
{
    public class RepositorioUsuario : IRepositorioUsuario
    {
        public StellarMindsContexto Contexto { get; set; }
        public RepositorioUsuario(StellarMindsContexto contexto)
        {
            Contexto = contexto;
        }
        public void Add(Usuario item)
        {try
            {
                Contexto.Usuarios.Add(item);
            Contexto.SaveChanges();
        }catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }


        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> FindAll()
        {
            return Contexto.Usuarios.ToList();
        }

        public Usuario FindByEmail(string nombreUser)
        {
          return Contexto.Usuarios.Where(u => u.NombreUser == nombreUser).SingleOrDefault();
        }

        public Usuario FindById(int id)
        {
            return Contexto.Usuarios.Where(u => u.Id == id).SingleOrDefault();
        }

        public void Update(int id, Usuario item)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> FindAllConPrestamoActivo()
        {
            throw new NotImplementedException();
        }
    }
}
