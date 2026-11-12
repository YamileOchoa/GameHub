using GameHub.Entidades;

namespace GameHub.Datos.Repositorios;

public interface IEstudioRepository
{
    Task<List<Estudio>> ObtenerTodosAsync(string? nombre, string? pais);

    Task<Estudio?> ObtenerPorIdAsync(int id);

    Task<bool> ExisteAsync(int id);

    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);

    Task AgregarAsync(Estudio estudio);

    Task ActualizarAsync(Estudio estudio);

    Task EliminarAsync(Estudio estudio);
}
