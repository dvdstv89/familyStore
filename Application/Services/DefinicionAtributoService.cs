using AutoMapper;
using Entidades.Entities.Atributos;
using Entidades.Interfaces;
using Negocio.Config;
using Negocio.Interfaces;
using Shared.DTOs.Atributos;

namespace Negocio.Services
{
    public class DefinicionAtributoService : BaseNomencladorService<DefinicionAtributo, DefinicionAtributoDto, GestionarDefinicionAtributoDto>, IDefinicionAtributoService
    {  
        public DefinicionAtributoService(IDefinicionAtributoRepository definicionAtributoRepository, IMapper mapper, SistemaSettings sistemaSettings) 
            : base(definicionAtributoRepository, mapper, sistemaSettings, "Definición de Atributo")
        {
        }
    }
}