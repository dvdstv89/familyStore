using AutoMapper;
using Entidades.Entities.Atributos;
using Entidades.Entities.Catalogo;
using Entidades.Entities.Finanzas;
using Shared.DTOs.Atributos;
using Shared.DTOs.Item;
using Shared.DTOs.Moneda;
using Shared.DTOs.Tag;

namespace Negocio.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Item → DTO
            CreateMap<Item, ItemDto>()
            .ForMember(dest => dest.Categoria,
                opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nombre : null))
            .ForMember(dest => dest.Tipo,
                opt => opt.MapFrom(src => src.Tipo.ToString()));

            CreateMap<CrearItemDto, Item>();

            CreateMap<ActualizarItemDto, Item>();

            CreateMap<Tag, TagDto>();
            CreateMap<GestionarTagDto, Tag>();

            CreateMap<Moneda, MonedaDto>();
            CreateMap<GestionarMonedaDto, Moneda>();

            CreateMap<DefinicionAtributo, DefinicionAtributoDto>();
            CreateMap<GestionarDefinicionAtributoDto, DefinicionAtributo>();
        }
    }
}
