using ApiPeliculas.Data;
using ApiPeliculas.Models;
using ApiPeliculas.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ApiPeliculas.Repository
{
    public class PeliculaRepositorio: IPeliculaRepositorio
    {
        private readonly AppDbContext _db;
        public PeliculaRepositorio(AppDbContext db)
        {
            _db = db;
        }

        public bool ActualizarPelicula(Pelicula pelicula)
        {
            pelicula.FechaModificacion = DateTime.Now;
            _db.Pelicula.Update(pelicula);
            return Guardar();
        }

        public bool BorrarPelicula(Pelicula pelicula)
        {
            _db.Pelicula.Remove(pelicula);
            return Guardar();
        }

        public ICollection<Pelicula> BuscarPelicula(string nombre)
        {
            return _db.Pelicula.Where(p => p.Nombre.Contains(nombre) || p.Descripcion.Contains(nombre)).ToList();
        }

        public bool CrearPelicula(Pelicula pelicula)
        {
            pelicula.FechaCreacion = DateTime.Now;
            _db.Pelicula.Add(pelicula);
            return Guardar();
        }

        public bool ExistePelicula(int id)
        {
            return _db.Pelicula.Any(p => p.Id == id);
        }

        public bool ExistePelicula(string nombre)
        {
            return _db.Pelicula.Any(p => p.Nombre.Trim() == nombre.Trim());
        }

        public bool ExistePeliculaUpdate(string nombre, int id)
        {
            return _db.Pelicula.Any(p => p.Nombre.Trim() == nombre.Trim() && p.Id != id);
        }

        public Pelicula? GetPelicula(int id)
        {
            return _db.Pelicula.FirstOrDefault(p => p.Id == id);
        }

        public ICollection<Pelicula> GetPeliculas()
        {
            return _db.Pelicula.OrderBy(p => p.Nombre).ToList();
        }

        public ICollection<Pelicula> GetPeliculasEnCategoria(int idCategoria)
        {
            return _db.Pelicula.Include(p => p.Categoria).Where(p => p.CategoriaId == idCategoria).ToList();
        }

        public bool Guardar()
        {
            return _db.SaveChanges() >= 0;
        }
    }
}
