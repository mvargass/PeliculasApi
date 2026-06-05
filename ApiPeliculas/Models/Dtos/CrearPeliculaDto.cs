using System.ComponentModel.DataAnnotations.Schema;

namespace ApiPeliculas.Models.Dtos
{
    public class CrearPeliculaDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public double Duracion { get; set; }
        public string Imagen { get; set; }
        public TipoClasificacion Clasificacion { get; set; }
        public int CategoriaId { get; set; }    
    }
}
