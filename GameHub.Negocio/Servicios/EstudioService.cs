using AutoMapper;
using GameHub.Datos.Repositorios;
using GameHub.Entidades;
using GameHub.Entidades.Dtos;
using GameHub.Negocio.Excepciones;

namespace GameHub.Negocio.Servicios;

public class EstudioService : IEstudioService
{
    private readonly IEstudioRepository _repositorio;
    private readonly IMapper _mapper;

    public EstudioService(IEstudioRepository repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    public async Task<List<EstudioDto>> ObtenerTodosAsync(string? nombre, string? pais)
    {
        var estudios = await _repositorio.ObtenerTodosAsync(nombre, pais);
        return _mapper.Map<List<EstudioDto>>(estudios);
    }

    public async Task<EstudioDto?> ObtenerPorIdAsync(int id)
    {
        var estudio = await _repositorio.ObtenerPorIdAsync(id);
        return estudio is null ? null : _mapper.Map<EstudioDto>(estudio);
    }

    public async Task<EstudioDto> CrearAsync(EstudioCrearDto dto)
    {
        // REGLA DE NEGOCIO 1: no puede haber dos estudios con el mismo nombre.
        if (await _repositorio.ExisteNombreAsync(dto.Nombre))
            throw new ReglaNegocioException($"Ya existe un estudio llamado '{dto.Nombre}'.");

        var estudio = _mapper.Map<Estudio>(dto);          // DTO de entrada -> Entidad
        await _repositorio.AgregarAsync(estudio);

        return _mapper.Map<EstudioDto>(estudio);          // Entidad -> DTO de lectura
    }

    public async Task<bool> ActualizarAsync(int id, EstudioActualizarDto dto)
    {
        var existente = await _repositorio.ObtenerPorIdAsync(id);
        if (existente is null)
            return false;

        // REGLA DE NEGOCIO 1 (también al actualizar): nombre único, ignorando al propio estudio.
        if (await _repositorio.ExisteNombreAsync(dto.Nombre, id))
            throw new ReglaNegocioException($"Ya existe otro estudio llamado '{dto.Nombre}'.");

        // REGLA DE NEGOCIO 2: el año de fundación no puede ser posterior al primer juego lanzado.
        if (existente.Videojuegos.Any(v => v.FechaLanzamiento.Year < dto.AnioFundacion))
        {
            var primerAnio = existente.Videojuegos.Min(v => v.FechaLanzamiento.Year);
            throw new ReglaNegocioException(
                $"El año de fundación ({dto.AnioFundacion}) no puede ser posterior al primer videojuego del estudio (lanzado en {primerAnio}).");
        }

        _mapper.Map(dto, existente);                      // DTO de entrada -> Entidad existente
        await _repositorio.ActualizarAsync(existente);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var existente = await _repositorio.ObtenerPorIdAsync(id);
        if (existente is null)
            return false;

        // REGLA DE NEGOCIO 3: no se puede eliminar un estudio que aún tiene videojuegos.
        if (existente.Videojuegos.Any())
            throw new ReglaNegocioException(
                $"No se puede eliminar el estudio '{existente.Nombre}' porque tiene {existente.Videojuegos.Count} videojuego(s) registrado(s).");

        await _repositorio.EliminarAsync(existente);
        return true;
    }
}
