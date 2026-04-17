using Shared.ApiClient.Base;
using Shared.ApiClient.Interfaces;
using Shared.DTOs.Item;

namespace Shared.ApiClient.Implementations
{
    public class ItemsApiClient : BaseApiClient, IItemsApiClient
    {
        private const string BaseEndpoint = "/api/items";

        public ItemsApiClient(HttpClient httpClient) : base(httpClient)
        {
        }

        public Task<List<ItemDto>> GetAllAsync()
            => GetAsync<List<ItemDto>>(BaseEndpoint) ?? Task.FromResult(new List<ItemDto>());

        public Task<ItemDto> GetByIdAsync(int id)
            => GetAsync<ItemDto>($"{BaseEndpoint}/{id}")!;

        public Task<int> CreateAsync(CrearItemDto dto)
            => PostAsync<CrearItemDto, int>(BaseEndpoint, dto)!;

        public Task UpdateAsync(int id, ActualizarItemDto dto)
            => PutAsync($"{BaseEndpoint}/{id}", dto);

        public Task DeleteAsync(int id)
            => DeleteAsync($"{BaseEndpoint}/{id}");
    }
}
