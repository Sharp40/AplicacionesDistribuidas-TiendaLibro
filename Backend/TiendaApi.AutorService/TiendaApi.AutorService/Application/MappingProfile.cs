using AutoMapper;
using TiendaApi.AutorService.Models;

namespace TiendaApi.AutorService.Application;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AutorLibro, AutorDto>()
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Apellido))
            .ForMember(dest => dest.FechaNacimiento, opt => opt.MapFrom(src => src.FechaNacimiento))
            .ForMember(dest => dest.AutorLibroGuid, opt => opt.MapFrom(src => src.AutorLibroGuid));
    }
}
