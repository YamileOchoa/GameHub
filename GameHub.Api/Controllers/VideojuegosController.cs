using GameHub.Entidades;
using GameHub.Entidades.Dtos;
using GameHub.Negocio.Excepciones;
using GameHub.Negocio.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers;

/// <summary>
/// Videojuegos. Solo usa servicios (por su interfaz) y DTOs:
/// nunca el DbContext ni las entidades.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VideojuegosController : GameHubControllerBase
{
    private readonly IVideojuegoService _videojuegos;

    public VideojuegosController(IVideojuegoService videojuegos)
    {
        _videojuegos = videojuegos;
    }

    /// <summary>
    /// Lista los videojuegos. Filtros opcionales por query string:
    /// titulo, genero, plataforma, precioMax y estudioId.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType<List<VideojuegoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<VideojuegoDto>>> Listar(
        [FromQuery] string? titulo,
        [FromQuery] string? genero,
        [FromQuery] string? plataforma,
        [FromQuery] decimal? precioMax,
        [FromQuery] int? estudioId)
    {
        var videojuegos = await _videojuegos.ObtenerTodosAsync(titulo, genero, plataforma, precioMax, estudioId);
        return Ok(videojuegos);
    }

    /// <summary>Obtiene un videojuego por su Id.</summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType<VideojuegoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VideojuegoDto>> ObtenerPorId(int id)
    {
        var videojuego = await _videojuegos.ObtenerPorIdAsync(id);
        if (videojuego is null)
            return NotFound();

        return Ok(videojuego);
    }

    /// <summary>Registra un videojuego nuevo.</summary>
    [Authorize(Roles = Roles.CatalogadorOCurador)]
    [HttpPost]
    [ProducesResponseType<VideojuegoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VideojuegoDto>> Crear([FromBody] VideojuegoCrearDto dto)
    {
        try
        {
            var creado = await _videojuegos.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (RecursoNoEncontradoException ex)
        {
            // El EstudioId enviado no existe: es un dato de entrada inválido -> 400.
            ModelState.AddModelError(nameof(dto.EstudioId), ex.Message);
            return ValidationProblem(ModelState);
        }
        catch (ReglaNegocioException ex)
        {
            return ConflictoDeNegocio(ex.Message);
        }
    }

    /// <summary>Actualiza un videojuego existente.</summary>
    [Authorize(Roles = Roles.CatalogadorOCurador)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] VideojuegoActualizarDto dto)
    {
        try
        {
            var actualizado = await _videojuegos.ActualizarAsync(id, dto);
            if (!actualizado)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return ConflictoDeNegocio(ex.Message);
        }
    }

    /// <summary>Elimina un videojuego.</summary>
    [Authorize(Roles = Roles.Curador)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _videojuegos.EliminarAsync(id);
        if (!eliminado)
            return NotFound();

        return NoContent();
    }
}