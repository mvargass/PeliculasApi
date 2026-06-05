using ApiPeliculas.Models.Dtos;
using ApiPeliculas.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPeliculas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepositorio _categoriaRepositorio;
        private readonly IMapper _mapper;
        public CategoriasController(ICategoriaRepositorio categoriaRepositorio, IMapper mapper)
        {
            _categoriaRepositorio = categoriaRepositorio;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetCategorias()
        {
            var categorias = _categoriaRepositorio.GetCategorias();
            var categoriasDto = _mapper.Map<List<Models.Dtos.CategoriaDto>>(categorias);
            return Ok(categoriasDto);
        }

        [HttpGet("{id:int}", Name = "GetCategoria")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult GetCategoria(int id)
        {
            var categoria = _categoriaRepositorio.GetCategoria(id);

            if (categoria == null) 
            {
                return NotFound();
            }

            var categoriaDto = _mapper.Map<CategoriaDto>(categoria);
            return Ok(categoriaDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CrearCategoriaDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CrearCategoria([FromBody] CrearCategoriaDto categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (categoria == null)
            {
                return BadRequest();
            }

            if (_categoriaRepositorio.ExisteCategoria(categoria.Nombre!))
            {
                ModelState.AddModelError("Error", $"Ya existe una categoria con el nombre {categoria.Nombre}");
                return BadRequest(ModelState);
            }

            var categoriaModelo = _mapper.Map<Models.Categoria>(categoria);
            var resultado = _categoriaRepositorio.CrearCategoria(categoriaModelo);
            if (!resultado)
            {
                ModelState.AddModelError("Error", $"Algo salió mal guardando la categoria {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetCategoria", new { id = categoriaModelo.Id }, categoria);
        }

        [HttpPatch("{id:int}", Name = "ActualizarCategoria")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ActualizarCategoria(int id, [FromBody] CategoriaDto categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (categoria == null || id != categoria.Id)
            {
                return BadRequest();
            }

            if (!_categoriaRepositorio.ExisteCategoria(id))
            {
                ModelState.AddModelError("Error", $"No existe una categoria con el ID {id}");
                return BadRequest(ModelState);
            }

            if (_categoriaRepositorio.ExisteCategoriaUpdate(id, categoria.Nombre!))
            {
                ModelState.AddModelError("Error", $"No es posible actualizar la categoria {id}, ya existe una categoria con el nombre {categoria.Nombre}");
                return BadRequest(ModelState);
            }

            var categoriaModelo = _mapper.Map<Models.Categoria>(categoria);
            if (!_categoriaRepositorio.ActualizarCategoria(categoriaModelo))
            {
                ModelState.AddModelError("Error", $"Algo salió mal guardando la categoria {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpPut("{id:int}", Name = "ActualizarPutCategoria")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ActualizarPutCategoria(int id, [FromBody] CategoriaDto categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (categoria == null || id != categoria.Id)
            {
                return BadRequest();
            }

            if (!_categoriaRepositorio.ExisteCategoria(id))
            {
                ModelState.AddModelError("Error", $"No existe una categoria con el ID {id}");
                return BadRequest(ModelState);
            }

            if (_categoriaRepositorio.ExisteCategoriaUpdate(id, categoria.Nombre!))
            {
                ModelState.AddModelError("Error", $"No es posible actualizar la categoria {id}, ya existe una categoria con el nombre {categoria.Nombre}");
                return BadRequest(ModelState);
            }

            var categoriaModelo = _mapper.Map<Models.Categoria>(categoria);
            if (!_categoriaRepositorio.ActualizarCategoria(categoriaModelo))
            {
                ModelState.AddModelError("Error", $"Algo salió mal guardando la categoria {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpDelete("{id:int}", Name = "EliminarCategoria")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult EliminarCategoria(int id)
        {
            var categoria = _categoriaRepositorio.GetCategoria(id);

            if (categoria == null)
            {
                return NotFound();
            }

            if (!_categoriaRepositorio.BorrarCategoria(categoria))
            {
                ModelState.AddModelError("Error", $"Algo salió mal borrando la categoria {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}