using Datos.Data;
using Entidades.Entities.Catalogo;
using Entidades.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Datos.Repositories
{
    public class ItemRepository : SimpleCrudRepository<Item>, IItemRepository
    {
        public ItemRepository(AppDbContext context) : base(context, context.Items)
        {
           
        }      

        public override async Task<Item?> GetByIdAsync(int id)
        {
            return await dbset
                .Include(i => i.Categoria)
                .FirstOrDefaultAsync(i => i.Id == id);
        }        
    }
}
