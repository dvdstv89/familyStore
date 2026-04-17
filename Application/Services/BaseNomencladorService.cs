using AutoMapper;
using Entidades.Entities;
using Entidades.Interfaces;
using Negocio.Config;

namespace Negocio.Services
{
    public abstract class BaseNomencladorService<T, DTO, GESTION_DTO> : BaseService<T, DTO, GESTION_DTO, GESTION_DTO>  where T : MyEntity
    {  
        public BaseNomencladorService(ISimpleCrudRepository<T> repo, IMapper mapper, SistemaSettings sistemaSettings, string entityName) :base(repo, mapper, sistemaSettings, entityName)
        {
           
        }
    }
}