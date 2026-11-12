using GameHub.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Datos.Repositorios;

public class EstudioRepository : IEstudioRepository
{
    private readonly GameHubContext _context;

    public EstudioRepository(GameHubContext context)
    {
        _context = context;
    }

    public async Task<List<Estudio>> ObtenerTodosAsync(string? nombre, string? pais)
    {
        // Solo lectura: AsNoTracking. Include(Videojuegos) permite calcular TotalVideojuegos en el mapeo.
        IQueryable<Estudio> consulta = _context.Estudios
            .AsNoTracking()
            .Include(e => e.Videojuegos);

        if (!string.IsNullOrWhiteSpace(nombre))
            consulta = consulta.Where(e => e.Nombre.Contains(nombre));

        if (!string.IsNullOrWhiteSpace(pais))
            consulta = consulta.Where(e => e.Pais.Contains(pais));

        return await consulta.OrderBy(e => e.Nombre).ToListAsync();
    }

    public async Task<Estudio?> ObtenerPorIdAsync(int id)
    {
        // Con seguimiento (tracking): la misma entidad se puede modificar y guardar.
        return await _context.Estudios
            .Include(e => e.Videojuegos)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> ExisteAsync(int id)
    {
        return await _context.Estudios.AnyAsync(e => e.Id == id);
    }

    public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
    {
        return await _context.Estudios
            .AnyAsync(e => e.Nombre == nombre && (excluirId == null || e.Id != excluirId));
    }

    public async Task AgregarAsync(Estudio estudio)
    {
        await _context.Estudios.AddAsync(estudio);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Estudio estudio)
    {
        // La entidad ya está rastreada (se obtuvo con ObtenerPorIdAsync): basta con guardar.
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Estudio estudio)
    {
        _context.Estudios.Remove(estudio);
        await _context.SaveChangesAsync();
    }
}
