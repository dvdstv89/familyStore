using AutoMapper;
using Entidades.Entities.Catalogo;
using Entidades.Interfaces;
using Negocio.Config;
using Negocio.Interfaces;
using Shared.DTOs.Tag;

namespace Negocio.Services
{
    public class TagService : BaseNomencladorService<Tag, TagDto, GestionarTagDto>, ITagService
    {    
        public TagService(ITagRepository tagRepository, IMapper mapper, SistemaSettings sistemaSettings) 
            : base(tagRepository, mapper, sistemaSettings, "Tag")
        {
        }
    }
}