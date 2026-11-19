using GameHub.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Datos.Repositorios;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly GameHubContext _context;
    public UsuarioRepositorio(GameHubContext context) => _context = context;

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);

    public async Task AgregarAsync(Usuario usuario) =>
        await _context.Usuarios.AddAsync(usuario);

    public async Task GuardarAsync() => await _context.SaveChangesAsync();
}