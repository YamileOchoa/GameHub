using AutoMapper;
using GameHub.Datos.Repositorios;
using GameHub.Entidades;
using GameHub.Entidades.Dtos;
using GameHub.Negocio.Excepciones;

namespace GameHub.Negocio.Servicios;

public class VideojuegoService : IVideojuegoService
{
    private readonly IVideojuegoRepository _videojuegos;
    private readonly IEstudioRepository _estudios;
    private readonly IMapper _mapper;

    public VideojuegoService(IVideojuegoRepository videojuegos, IEstudioRepository estudios, IMapper mapper)
    {
        _videojuegos = videojuegos;
        _estudios = estudios;
        _mapper = mapper;
    }

    public async Task<List<VideojuegoDto>> ObtenerTodosAsync(
        string? titulo, string? genero, string? plataforma, decimal? precioMax, int? estudioId)
    {
        var lista = await _videojuegos.ObtenerTodosAsync(titulo, genero, plataforma, precioMax, estudioId);
        return _mapper.Map<List<VideojuegoDto>>(lista);
    }

    public async Task<VideojuegoDto?> ObtenerPorIdAsync(int id)
    {
        var videojuego = await _videojuegos.ObtenerPorIdAsync(id);
        return videojuego is null ? null : _mapper.Map<VideojuegoDto>(videojuego);
    }

    public async Task<List<VideojuegoDto>?> ObtenerPorEstudioAsync(int estudioId)
    {
        if (!await _estudios.ExisteAsync(estudioId))
            return null;

        var lista = await _videojuegos.ObtenerTodosAsync(null, null, null, null, estudioId);
        return _mapper.Map<List<VideojuegoDto>>(lista);
    }

    public async Task<VideojuegoDto> CrearAsync(VideojuegoCrearDto dto)
    {
        var estudio = await _estudios.ObtenerPorIdAsync(dto.EstudioId)
            ?? throw new RecursoNoEncontradoException($"El estudio con Id {dto.EstudioId} no existe.");

        var videojuego = _mapper.Map<Videojuego>(dto);    // DTO de entrada -> Entidad

        // REGLA DE NEGOCIO 4: un videojuego no puede lanzarse antes de que exista su estudio.
        ValidarFechaLanzamiento(videojuego.FechaLanzamiento, estudio);

        // REGLA DE NEGOCIO 5: no se repite el mismo título en la misma plataforma para un estudio.
        if (await _videojuegos.ExisteDuplicadoAsync(videojuego.Titulo, videojuego.EstudioId, videojuego.Plataforma))
            throw new ReglaNegocioException(
                $"El estudio '{estudio.Nombre}' ya tiene registrado '{videojuego.Titulo}' para la plataforma '{videojuego.Plataforma}'.");

        await _videojuegos.AgregarAsync(videojuego);

        // Se vuelve a consultar para traer el Estudio y poder mapear su nombre al DTO.
        var creado = await _videojuegos.ObtenerPorIdAsync(videojuego.Id);
        return _mapper.Map<VideojuegoDto>(creado);
    }

    public async Task<bool> ActualizarAsync(int id, VideojuegoActualizarDto dto)
    {
        var existente = await _videojuegos.ObtenerPorIdAsync(id);
        if (existente is null)
            return false;

        var fecha = dto.FechaLanzamiento.GetValueOrDefault();

        // REGLA DE NEGOCIO 4 (al actualizar)
        ValidarFechaLanzamiento(fecha, existente.Estudio);

        // REGLA DE NEGOCIO 5 (al actualizar): se ignora el propio registro.
        if (await _videojuegos.ExisteDuplicadoAsync(dto.Titulo, existente.EstudioId, dto.Plataforma, id))
            throw new ReglaNegocioException(
                $"El estudio '{existente.Estudio.Nombre}' ya tiene registrado '{dto.Titulo}' para la plataforma '{dto.Plataforma}'.");

        _mapper.Map(dto, existente);                      // DTO de entrada -> Entidad existente
        await _videojuegos.ActualizarAsync(existente);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var existente = await _videojuegos.ObtenerPorIdAsync(id);
        if (existente is null)
            return false;

        await _videojuegos.EliminarAsync(existente);
        return true;
    }

    private static void ValidarFechaLanzamiento(DateOnly fecha, Estudio estudio)
    {
        if (fecha.Year < estudio.AnioFundacion)
            throw new ReglaNegocioException(
                $"El videojuego no puede lanzarse en {fecha.Year}: el estudio '{estudio.Nombre}' se fundó en {estudio.AnioFundacion}.");
    }
}
