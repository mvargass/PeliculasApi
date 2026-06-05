using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Models.Dtos
{
    public class CrearCategoriaDto
    {
        [Required(ErrorMessage = "Debe Ingresar un nombre para la categoria")]
        [MaxLength(100, ErrorMessage = "El numero maximo de caracteres es de 100")]
        public string? Nombre { get; set; }
    }
}
