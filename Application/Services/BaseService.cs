using AutoMapper;
using Entidades.Entities;
using Entidades.Interfaces;
using Negocio.Config;
using Negocio.Util;
using Shared.Exceptions;

namespace Negocio.Services
{
    public abstract class BaseService<T, DTO, CREATE_DTO, UPDATE_DTO> where T : MyEntity
    {  
        protected readonly IMapper mapper;
        protected readonly GenericMessage genericMessage;
        protected readonly SistemaSettings sistemaSettings;
        protected readonly ISimpleCrudRepository<T> repo;

        public BaseService(ISimpleCrudRepository<T> repo, IMapper mapper, SistemaSettings sistemaSettings, string entityName)
        {
            this.repo = repo;
            this.mapper = mapper;
            this.sistemaSettings = sistemaSettings;
            genericMessage = new GenericMessage(entityName);
        }

        public virtual async Task<List<DTO>> GetAllAsync()
        {
            var result = await repo.GetAllAsync();
            if (result.Count == 0)
                throw new NotFoundException(genericMessage.NotFoundMesaggeCount());
            return mapper.Map<List<DTO>>(result);
        }

        public virtual async Task<DTO?> GetById(int id)
        {
            var result = await repo.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(genericMessage.NotFoundMesagge(id));
            return mapper.Map<DTO>(result);
        }

        public virtual async Task<int> Create(CREATE_DTO dto)
        {
            var result = mapper.Map<T>(dto);
            await repo.AddAsync(result);
            return result.Id;
        }

        public async Task Update(int id, UPDATE_DTO dto)
        {
            var result = await repo.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(genericMessage.NotFoundMesagge(id));
            mapper.Map(dto, result);
            await repo.UpdateAsync(result);
        }

        public virtual async Task Delete(int id)
        {
            var result = await repo.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(genericMessage.NotFoundMesagge(id));
            await repo.DeleteAsync(result);
        }
    }
}