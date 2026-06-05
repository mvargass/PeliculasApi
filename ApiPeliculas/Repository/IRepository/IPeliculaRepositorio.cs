using ApiPeliculas.Models;

namespace ApiPeliculas.Repository.IRepository
{
    public interface IPeliculaRepositorio
    {
        ICollection<Pelicula> GetPeliculas();
        ICollection<Pelicula> GetPeliculasEnCategoria(int idCategoria);
        ICollection<Pelicula> BuscarPelicula(string nombre);
        Pelicula? GetPelicula(int id);
        bool ExistePelicula(int id);
        bool ExistePelicula(string nombre);
        bool ExistePeliculaUpdate(string nombre, int id);
        bool CrearPelicula(Pelicula pelicula);
        bool ActualizarPelicula(Pelicula pelicula);
        bool BorrarPelicula(Pelicula pelicula);
        bool Guardar();
    }
}
