using GameHub.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Datos.Repositorios;

public class VideojuegoRepository : IVideojuegoRepository
{
    private readonly GameHubContext _context;

    public VideojuegoRepository(GameHubContext context)
    {
        _context = context;
    }

    public async Task<List<Videojuego>> ObtenerTodosAsync(
        string? titulo, string? genero, string? plataforma, decimal? precioMax, int? estudioId)
    {
        // Include(Estudio) permite que el mapeo tome el nombre del estudio.
        IQueryable<Videojuego> consulta = _context.Videojuegos
            .AsNoTracking()
            .Include(v => v.Estudio);

        if (!string.IsNullOrWhiteSpace(titulo))
            consulta = consulta.Where(v => v.Titulo.Contains(titulo));

        if (!string.IsNullOrWhiteSpace(genero))
            consulta = consulta.Where(v => v.Genero.Contains(genero));

        if (!string.IsNullOrWhiteSpace(plataforma))
            consulta = consulta.Where(v => v.Plataforma == plataforma);

        if (precioMax.HasValue)
            consulta = consulta.Where(v => v.Precio <= precioMax.Value);

        if (estudioId.HasValue)
            consulta = consulta.Where(v => v.EstudioId == estudioId.Value);

        return await consulta
            .OrderBy(v => v.Titulo)
            .ThenBy(v => v.Plataforma)
            .ToListAsync();
    }

    public async Task<Videojuego?> ObtenerPorIdAsync(int id)
    {
        return await _context.Videojuegos
            .Include(v => v.Estudio)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> ExisteDuplicadoAsync(string titulo, int estudioId, string plataforma, int? excluirId = null)
    {
        return await _context.Videojuegos.AnyAsync(v =>
            v.EstudioId == estudioId &&
            v.Titulo == titulo &&
            v.Plataforma == plataforma &&
            (excluirId == null || v.Id != excluirId));
    }

    public async Task AgregarAsync(Videojuego videojuego)
    {
        await _context.Videojuegos.AddAsync(videojuego);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Videojuego videojuego)
    {
        // La entidad ya está rastreada (se obtuvo con ObtenerPorIdAsync): basta con guardar.
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Videojuego videojuego)
    {
        _context.Videojuegos.Remove(videojuego);
        await _context.SaveChangesAsync();
    }
}
