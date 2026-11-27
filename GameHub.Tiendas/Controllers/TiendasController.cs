using GameHub.Tiendas.Datos;
using GameHub.Tiendas.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Tiendas.Controllers;

[ApiController]
[Authorize]
[Route("api/tiendas")]
public class TiendasController(TiendaRepositorio repositorio) : ControllerBase
{
    // GET /api/tiendas
    [HttpGet]
    public ActionResult<IReadOnlyList<Tienda>> Listar() => Ok(repositorio.ObtenerTodas());

    // GET /api/tiendas/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Tienda> ObtenerPorId(int id)
    {
        var tienda = repositorio.ObtenerPorId(id);
        return tienda is null ? NotFound() : Ok(tienda);
    }
}
