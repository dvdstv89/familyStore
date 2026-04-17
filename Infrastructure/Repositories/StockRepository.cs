using Datos.Data;
using Entidades.Entities.Inventario;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class StockRepository : SimpleCrudRepository<Stock>, IStockRepository
    { 
        public StockRepository(AppDbContext context):base(context, context.Stocks)
        {
            
        }
    }
}