using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameHub.Datos.Repositorios;
using GameHub.Entidades;
using GameHub.Entidades.Dtos;
using GameHub.Negocio.Configuracion;
using GameHub.Negocio.Excepciones;
using Microsoft.IdentityModel.Tokens;

namespace GameHub.Negocio.Servicios;

public class AuthServicio : IAuthServicio
{
    private readonly IUsuarioRepositorio _repo;
    private readonly JwtOpciones _jwt;

    public AuthServicio(IUsuarioRepositorio repo, JwtOpciones jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    public async Task RegistrarAsync(RegistroDto dto)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();

        if (await _repo.ObtenerPorCorreoAsync(correo) is not null)
            throw new ReglaNegocioException("Ya existe un usuario con ese correo.");

        await _repo.AgregarAsync(new Usuario
        {
            Correo = correo,
            ClaveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave),
            Rol = Roles.Catalogador   
        });
        await _repo.GuardarAsync();
    }

    public async Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        var usuario = await _repo.ObtenerPorCorreoAsync(dto.Correo.Trim().ToLowerInvariant());

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash))
            return null;   // mismo resultado si el correo no existe o la clave falla

        return GenerarToken(usuario);
    }

    private TokenDto GenerarToken(Usuario u)
    {
        var expira = DateTime.UtcNow.AddMinutes(_jwt.Minutos);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, u.Correo),
            new Claim("role", u.Rol),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Clave));
        var token = new JwtSecurityToken(
            issuer: _jwt.Emisor,
            audience: _jwt.Audiencia,
            claims: claims,
            expires: expira,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new TokenDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiracion = expira
        };
    }
}