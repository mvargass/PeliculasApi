using ApiPeliculas.Models.Dtos;
using AutoMapper;

namespace ApiPeliculas.PeliculasMapper
{
    public class MapperProfile: Profile
    {
        public MapperProfile()
        {
            //Categorias
            CreateMap<Models.Categoria, CategoriaDto>().ReverseMap();   
            CreateMap<Models.Categoria, CrearCategoriaDto>().ReverseMap();

            //Peliculas
            CreateMap<Models.Pelicula, PeliculaDto>().ReverseMap();
            CreateMap<Models.Pelicula, CrearPeliculaDto>().ReverseMap();
        }
    }
}
