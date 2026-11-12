using GameHub.Entidades.Dtos;

namespace GameHub.Negocio.Servicios;

public interface IVideojuegoService
{
    Task<List<VideojuegoDto>> ObtenerTodosAsync(string? titulo, string? genero, string? plataforma, decimal? precioMax, int? estudioId);

    Task<VideojuegoDto?> ObtenerPorIdAsync(int id);

    /// <returns>null si el estudio no existe; lista (posiblemente vacía) si existe.</returns>
    Task<List<VideojuegoDto>?> ObtenerPorEstudioAsync(int estudioId);

    /// <exception cref="Excepciones.RecursoNoEncontradoException">Si el EstudioId no existe.</exception>
    /// <exception cref="Excepciones.ReglaNegocioException">Juego duplicado o lanzamiento anterior a la fundación del estudio.</exception>
    Task<VideojuegoDto> CrearAsync(VideojuegoCrearDto dto);

    /// <returns>false si el videojuego no existe.</returns>
    /// <exception cref="Excepciones.ReglaNegocioException">Juego duplicado o lanzamiento anterior a la fundación del estudio.</exception>
    Task<bool> ActualizarAsync(int id, VideojuegoActualizarDto dto);

    /// <returns>false si el videojuego no existe.</returns>
    Task<bool> EliminarAsync(int id);
}
