using AutoMapper;
using TiendaApi.LibroService.Models;

namespace TiendaApi.LibroService.Application;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<LibreriaMaterial, LibroMaterialDto>()
            .ForMember(dest => dest.LibreriaMaterialId, opt => opt.MapFrom(src => src.LibreriaMaterialId))
            .ForMember(dest => dest.Titulo, opt => opt.MapFrom(src => src.Titulo))
            .ForMember(dest => dest.FechaPublicacion, opt => opt.MapFrom(src => src.FechaPublicacion))
            .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
            .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.Stock))
            .ForMember(dest => dest.AutorLibro, opt => opt.MapFrom(src => src.AutorLibro));
    }
}
