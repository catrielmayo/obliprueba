using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAccesoDatos
{
    public class RepositorioEquipo : IRepositorioEquipo
    {
        public StellarMindsContexto Contexto { get; set; }
        public RepositorioEquipo(StellarMindsContexto contexto)
        {
            Contexto = contexto;
        }

        public void Add(Equipo item)
        {

            Contexto.Equipos.Add(item);
            Contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            if (id > 0)
            {
                Equipo equipoBuscado = FindById(id);
                if (equipoBuscado != null)
                {

                    //if (!equipoEstaEnPrestamo(equipoBuscado))
                    //   {
                    Contexto.Equipos.Remove(equipoBuscado);
                    Contexto.SaveChanges();
                    //}
                    // else {
                    //     throw new Exception("No se puede eliminar el equipo porque está asociado a un préstamo activo.");
                    //  }
                }
                else
                {
                    throw new Exception("El ID del equipo no es válido.");
                }
            }
        }

        public IEnumerable<Equipo> FindAll()
        {
            return Contexto.Equipos;
        }

        public Equipo FindById(int id)
        {
            return Contexto.Equipos.Where(p => p.Id == id).SingleOrDefault();
        }

        public void Update(int id, Equipo item)
        {
            if (id > 0)
            {
                // item.Validar();
                Equipo EquipoBuscado = FindById(id);
                EquipoBuscado.Modelo = item.Modelo;
                EquipoBuscado.Stock = item.Stock;
                EquipoBuscado.Marca = item.Marca;

                Contexto.SaveChanges();
            }
            else
            {
                throw new DatosInvalidosException("El id no es correcto");
            }
        }
    }
}
