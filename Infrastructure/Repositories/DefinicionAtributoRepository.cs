using Datos.Data;
using Entidades.Entities.Atributos;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class DefinicionAtributoRepository : SimpleCrudRepository<DefinicionAtributo>, IDefinicionAtributoRepository
    {       
        public DefinicionAtributoRepository(AppDbContext context) : base(context, context.DefinicionAtributo)
        {
           
        }       
    }
}