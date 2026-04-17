using Shared.DTOs.Item;

namespace Negocio.Interfaces
{
    public interface IItemService
    {
        Task<List<ItemDto>> GetAllAsync();       
        Task<ItemDto?> GetById(int id);
        Task<int> Create(CrearItemDto dto);
        Task Update(int id, ActualizarItemDto dto);
        Task Delete(int id);
    }
}
