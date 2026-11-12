using GameHub.Entidades;

namespace GameHub.Datos.Repositorios;

public interface IVideojuegoRepository
{
    Task<List<Videojuego>> ObtenerTodosAsync(string? titulo, string? genero, string? plataforma, decimal? precioMax, int? estudioId);

    Task<Videojuego?> ObtenerPorIdAsync(int id);

    Task<bool> ExisteDuplicadoAsync(string titulo, int estudioId, string plataforma, int? excluirId = null);

    Task AgregarAsync(Videojuego videojuego);

    Task ActualizarAsync(Videojuego videojuego);

    Task EliminarAsync(Videojuego videojuego);
}
