using Datos.Data;
using Entidades.Entities.Finanzas;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class MonedaRepository : SimpleCrudRepository<Moneda>, IMonedaRepository
    { 
        public MonedaRepository(AppDbContext context):base(context, context.Monedas)
        {
            
        }
    }
}