using GameHub.Entidades;
using GameHub.Entidades.Dtos;
using GameHub.Negocio.Excepciones;
using GameHub.Negocio.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers;

/// <summary>
/// Estudios de videojuegos. Solo usa servicios (por su interfaz) y DTOs:
/// nunca el DbContext ni las entidades.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstudiosController : GameHubControllerBase
{
    private readonly IEstudioService _estudios;
    private readonly IVideojuegoService _videojuegos;

    public EstudiosController(IEstudioService estudios, IVideojuegoService videojuegos)
    {
        _estudios = estudios;
        _videojuegos = videojuegos;
    }

    /// <summary>Lista los estudios. Filtros opcionales por nombre y país (query string).</summary>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType<List<EstudioDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EstudioDto>>> Listar([FromQuery] string? nombre, [FromQuery] string? pais)
    {
        var estudios = await _estudios.ObtenerTodosAsync(nombre, pais);
        return Ok(estudios);
    }

    /// <summary>Obtiene un estudio por su Id.</summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType<EstudioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EstudioDto>> ObtenerPorId(int id)
    {
        var estudio = await _estudios.ObtenerPorIdAsync(id);
        if (estudio is null)
            return NotFound();

        return Ok(estudio);
    }

    /// <summary>Ruta anidada: lista los videojuegos de un estudio.</summary>
    [AllowAnonymous]
    [HttpGet("{estudioId:int}/videojuegos")]
    [ProducesResponseType<List<VideojuegoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<VideojuegoDto>>> ListarVideojuegosDelEstudio(int estudioId)
    {
        var videojuegos = await _videojuegos.ObtenerPorEstudioAsync(estudioId);
        if (videojuegos is null)
            return NotFound();

        return Ok(videojuegos);
    }

    /// <summary>Registra un estudio nuevo.</summary>
    [Authorize(Roles = Roles.CatalogadorOCurador)]
    [HttpPost]
    [ProducesResponseType<EstudioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EstudioDto>> Crear([FromBody] EstudioCrearDto dto)
    {
        try
        {
            var creado = await _estudios.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (ReglaNegocioException ex)
        {
            return ConflictoDeNegocio(ex.Message);
        }
    }

    /// <summary>Actualiza un estudio existente.</summary>
    [Authorize(Roles = Roles.CatalogadorOCurador)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] EstudioActualizarDto dto)
    {
        try
        {
            var actualizado = await _estudios.ActualizarAsync(id, dto);
            if (!actualizado)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return ConflictoDeNegocio(ex.Message);
        }
    }

    /// <summary>Elimina un estudio (solo si no tiene videojuegos).</summary>
    [Authorize(Roles = Roles.Curador)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var eliminado = await _estudios.EliminarAsync(id);
            if (!eliminado)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return ConflictoDeNegocio(ex.Message);
        }
    }
}