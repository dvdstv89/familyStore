using Shared.DTOs.Moneda;

namespace Negocio.Interfaces
{
    public interface IMonedaService
    {
        Task<List<MonedaDto>> GetAllAsync();
        Task<MonedaDto?> GetById(int id);
        Task<int> Create(GestionarMonedaDto dto);
        Task Update(int id, GestionarMonedaDto dto);
        Task Delete(int id);
    }
}
