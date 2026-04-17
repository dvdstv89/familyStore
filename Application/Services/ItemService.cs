using AutoMapper;
using Entidades.Entities.Catalogo;
using Entidades.Interfaces;
using Negocio.Config;
using Negocio.Interfaces;
using Shared.DTOs.Item;
using Shared.Exceptions;

namespace Negocio.Services
{
    public class ItemService : BaseService<Item, ItemDto, CrearItemDto, ActualizarItemDto>, IItemService
    {   
        public ItemService(IItemRepository itemRepository, IMapper mapper, SistemaSettings sistemaSettings) 
            : base(itemRepository, mapper, sistemaSettings, "Item")
        {
            
        }       

        public override async Task Delete(int id)
        {
            var item = await repo.GetByIdAsync(id);
            if (item == null)
                throw new NotFoundException(genericMessage.NotFoundMesagge(id));
            item.Activo = false;
            await repo.UpdateAsync(item);
        }
    }
}