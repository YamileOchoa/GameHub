using GameHub.Entidades.Dtos;

namespace GameHub.Negocio.Servicios;

public interface IEstudioService
{
    Task<List<EstudioDto>> ObtenerTodosAsync(string? nombre, string? pais);

    Task<EstudioDto?> ObtenerPorIdAsync(int id);

    /// <exception cref="Excepciones.ReglaNegocioException">Si ya existe un estudio con ese nombre.</exception>
    Task<EstudioDto> CrearAsync(EstudioCrearDto dto);

    /// <returns>false si el estudio no existe.</returns>
    /// <exception cref="Excepciones.ReglaNegocioException">Nombre duplicado o año de fundación incoherente.</exception>
    Task<bool> ActualizarAsync(int id, EstudioActualizarDto dto);

    /// <returns>false si el estudio no existe.</returns>
    /// <exception cref="Excepciones.ReglaNegocioException">Si el estudio todavía tiene videojuegos.</exception>
    Task<bool> EliminarAsync(int id);
}
