using Datos.Data;
using Entidades.Entities.Atributos;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class ValorAtributoRepository : SimpleCrudRepository<ValorAtributoItem>, IValorAtributoRepository
    {       
        public ValorAtributoRepository(AppDbContext context) : base(context, context.ValorAtributoItem)
        {
           
        }       
    }
}