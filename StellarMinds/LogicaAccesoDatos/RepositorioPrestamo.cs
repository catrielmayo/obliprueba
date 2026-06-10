using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace LogicaAccesoDatos
{
    public class RepositorioPrestamo : IRepositorioPrestamo
    {
        public StellarMindsContexto Contexto { get; set; }
        public RepositorioPrestamo(StellarMindsContexto contexto)
        {
            Contexto = contexto;
        }
        public void Add(Prestamo item)
        {
            item.Validar();

            foreach (Equipo equipo in item.Equipos)
            {
                equipo.Stock--;
            }

            Contexto.Prestamos.Add(item);
            Contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Prestamo> FindAll()
        {
            return Contexto.Prestamos.ToList();
        }

        public Prestamo FindById(int id)
        {
            return Contexto.Prestamos
                .Include(p => p.Equipos)
                .Where(p => p.Id == id)
                .SingleOrDefault();
        }

        public void Update(int id, Prestamo item)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> FindAllConPrestamoActivo()
        {
            return Contexto.Prestamos
                .Where(p => !p.Devuelto)
                .Select(p => p.Usuario)
                .Distinct()
                .ToList();
        }
        
        public void Devolver(int id)
        {
            Prestamo prestamo = FindById(id);

            foreach (Equipo equipo in prestamo.Equipos)
            {
                equipo.Stock++;
            }

            prestamo.Devuelto = true;
            prestamo.FechaFin = DateTime.Now;

            Contexto.SaveChanges();
        }

        public IEnumerable<Prestamo> FindAllByUserId(int id)
        {
            return Contexto.Prestamos.Where(p => p.Usuario.Id == id && p.Devuelto == false)
        .ToList();
        }

        public IEnumerable<Prestamo> FindAllByNombreUser(string nombreUser)
        {
            return Contexto.Prestamos.Where(p => p.Usuario.NombreUser == nombreUser && p.Devuelto == false)
        .ToList();
        }

        
    }
}
