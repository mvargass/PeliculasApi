using ApiPeliculas.Models;

namespace ApiPeliculas.Repository.IRepository
{
    public interface ICategoriaRepositorio
    {
        ICollection<Categoria> GetCategorias();
        Categoria? GetCategoria(int id);
        bool ExisteCategoria(int id);
        bool ExisteCategoria(string nombre);
        bool ExisteCategoriaUpdate(int id, string nombre);
        bool CrearCategoria(Categoria categoria);
        bool ActualizarCategoria(Categoria categoria);  
        bool BorrarCategoria(Categoria categoria);
        bool Guardar();
    }
}
