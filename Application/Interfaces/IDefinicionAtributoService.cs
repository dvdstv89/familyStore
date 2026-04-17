using Shared.DTOs.Atributos;
namespace Negocio.Interfaces
{
    public interface IDefinicionAtributoService
    {
        Task<List<DefinicionAtributoDto>> GetAllAsync();
        Task<DefinicionAtributoDto?> GetById(int id);
        Task<int> Create(GestionarDefinicionAtributoDto dto);
        Task Update(int id, GestionarDefinicionAtributoDto dto);
        Task Delete(int id);
    }
}
