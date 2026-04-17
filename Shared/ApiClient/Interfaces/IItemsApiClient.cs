using Shared.DTOs.Item;

namespace Shared.ApiClient.Interfaces
{
    public interface IItemsApiClient
    {
        Task<List<ItemDto>> GetAllAsync();
        Task<ItemDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CrearItemDto dto);
        Task UpdateAsync(int id, ActualizarItemDto dto);
        Task DeleteAsync(int id);
    }
}
