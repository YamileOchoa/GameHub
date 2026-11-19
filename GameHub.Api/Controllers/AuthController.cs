using GameHub.Entidades.Dtos;
using GameHub.Negocio.Excepciones;
using GameHub.Negocio.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthServicio _auth;
    public AuthController(IAuthServicio auth) => _auth = auth;

    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<IActionResult> Registro(RegistroDto dto)
    {
        try
        {
            await _auth.RegistrarAsync(dto);
            return StatusCode(201, new { mensaje = "Usuario registrado." });
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        var token = await _auth.LoginAsync(dto);
        return token is null
            ? Unauthorized(new { mensaje = "Credenciales inválidas." })
            : Ok(token);
    }

    [Authorize]
    [HttpGet("perfil")]
    public ActionResult<PerfilDto> Perfil() => Ok(new PerfilDto
    {
        Correo = User.FindFirst("email")?.Value ?? "",
        Rol = User.FindFirst("role")?.Value ?? ""
    });
}