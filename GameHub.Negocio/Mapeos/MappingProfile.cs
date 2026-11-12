using AutoMapper;
using GameHub.Entidades;
using GameHub.Entidades.Dtos;

namespace GameHub.Negocio.Mapeos;

/// <summary>
/// Único perfil de AutoMapper de la solución: todos los mapeos entre entidades y DTOs.
/// No se usa ReverseMap(): cada DTO tiene un único sentido y un único propósito.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<Estudio, EstudioDto>()
            .ForMember(dest => dest.TotalVideojuegos,
                       opt => opt.MapFrom(src => src.Videojuegos.Count));

        CreateMap<EstudioCrearDto, Estudio>();

        CreateMap<EstudioActualizarDto, Estudio>();


        CreateMap<Videojuego, VideojuegoDto>()
            .ForMember(dest => dest.Estudio,
                       opt => opt.MapFrom(src => src.Estudio.Nombre));

        CreateMap<VideojuegoCrearDto, Videojuego>()
            .ForMember(dest => dest.FechaLanzamiento,
                       opt => opt.MapFrom(src => src.FechaLanzamiento.GetValueOrDefault()));

        CreateMap<VideojuegoActualizarDto, Videojuego>()
            .ForMember(dest => dest.FechaLanzamiento,
                       opt => opt.MapFrom(src => src.FechaLanzamiento.GetValueOrDefault()));
    }
}
