using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers;

/// <summary>
/// Base común de los controladores: centraliza cómo se responde un 409 Conflict
/// cuando la capa de Negocio lanza una ReglaNegocioException.
/// </summary>
[ApiController]
public abstract class GameHubControllerBase : ControllerBase
{
    protected ConflictObjectResult ConflictoDeNegocio(string detalle)
    {
        return Conflict(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Regla de negocio incumplida",
            Detail = detalle
        });
    }
}
