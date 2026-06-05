using ApiPeliculas.Models;
using ApiPeliculas.Models.Dtos;
using ApiPeliculas.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPeliculas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculasController : ControllerBase
    {
        private readonly IPeliculaRepositorio _repositorio;
        private readonly IMapper _mapper;
        public PeliculasController(IPeliculaRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetPeliculas()
        {
            var peliculas = _repositorio.GetPeliculas();
            var peliculasDto = _mapper.Map<List<PeliculaDto>>(peliculas);
            return Ok(peliculasDto);
        }

        [HttpGet("{id:int}", Name = "GetPelicula")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPelicula(int id)
        {
            var pelicula = _repositorio.GetPelicula(id);
            if (pelicula == null)
            {
                return NotFound();
            }

            var peliculaDto = _mapper.Map<PeliculaDto>(pelicula);
            return Ok(peliculaDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PeliculaDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CrearPelicula([FromBody] CrearPeliculaDto peliculaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (peliculaDto == null)
            {
                return BadRequest();
            }
                
            if (_repositorio.ExistePelicula(peliculaDto.Nombre))
            {
                ModelState.AddModelError("Error", $"Ya existe una pelicula con el nombre {peliculaDto.Nombre}");
                return BadRequest(ModelState);
            }

            var pelicula = _mapper.Map<Pelicula>(peliculaDto);

            if (!_repositorio.CrearPelicula(pelicula))
            {
                ModelState.AddModelError("Error", $"Algo salió mal al guardar la pelicula {pelicula.Nombre}");
                return StatusCode(500, ModelState);
            }

            var returnPeliculaDto = _mapper.Map<PeliculaDto>(pelicula);

            return CreatedAtRoute("GetPelicula", new { id = pelicula.Id }, returnPeliculaDto);
        }

        [HttpPatch("{id:int}", Name = "ActualizarPelicula")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ActualizarPelicula(int id, [FromBody] PeliculaDto peliculaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (peliculaDto == null || peliculaDto.Id != id) {
                return BadRequest();
            }

            if (!_repositorio.ExistePelicula(id))
            {
                return NotFound($"No se encontró la pelicula con ID {id}");
            }

            if (_repositorio.ExistePeliculaUpdate(peliculaDto.Nombre, id))
            {
                ModelState.AddModelError("Error", $"No es posible actualizar la pelicula {id}, ya existe una pelicula con el nombre {categoria.Nombre}");
                return BadRequest(ModelState);
            }

            var pelicula = _mapper.Map<Pelicula>(peliculaDto);
            if (!_repositorio.ActualizarPelicula(pelicula))
            {
                ModelState.AddModelError("Error", $"Algo salió mal guardando la pelicula {peliculaDto.Nombre}");
                return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
            }

            return NoContent();

        }


    }
}
