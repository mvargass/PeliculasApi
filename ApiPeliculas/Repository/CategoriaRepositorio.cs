using ApiPeliculas.Data;
using ApiPeliculas.Models;
using ApiPeliculas.Repository.IRepository;

namespace ApiPeliculas.Repository
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly AppDbContext _db;
        public CategoriaRepositorio(AppDbContext db)
        {
            _db = db;
        }
        public bool ActualizarCategoria(Categoria categoria)
        {
            categoria.FechaModificacion = DateTime.Now;
            _db.Categoria.Update(categoria);
            return Guardar();
        }

        public bool BorrarCategoria(Categoria categoria)
        {
            _db.Categoria.Remove(categoria);
            return Guardar();
        }

        public bool CrearCategoria(Categoria categoria)
        {
            categoria.FechaCreacion = DateTime.Now;
            _db.Categoria.Add(categoria);
            return Guardar();
        }

        public bool ExisteCategoria(int id)
        {
            return _db.Categoria.Any(c => c.Id == id);
        }

        public bool ExisteCategoria(string nombre)
        {
            return _db.Categoria.Any(c => c.Nombre.ToLower().Trim() == nombre.ToLower().Trim());
        }

        public bool ExisteCategoriaUpdate(int id, string nombre)
        {
            return _db.Categoria.Any(c => c.Nombre.ToLower().Trim() == nombre.ToLower().Trim() && c.Id != id);
        }

        public Categoria? GetCategoria(int id)
        {
            return _db.Categoria.FirstOrDefault(c => c.Id == id);
        }

        public ICollection<Categoria> GetCategorias()
        {
            return _db.Categoria.OrderBy(c => c.Nombre).ToList();
        }

        public bool Guardar()
        {
            return _db.SaveChanges() >= 0;
        }
    }
}
