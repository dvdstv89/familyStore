using Shared.DTOs.Tag;

namespace Negocio.Interfaces
{
    public interface ITagService
    {
        Task<List<TagDto>> GetAllAsync();
        Task<TagDto?> GetById(int id);
        Task<int> Create(GestionarTagDto dto);
        Task Update(int id, GestionarTagDto dto);
        Task Delete(int id);
    }
}
