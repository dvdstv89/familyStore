using Datos.Data;
using Entidades.Entities.Catalogo;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class CategoriaAtributoRepository : SimpleCrudRepository<CategoriaAtributo>, ICategoriaAtributoRepository
    { 
        public CategoriaAtributoRepository(AppDbContext context):base(context, context.CategoriaAtributos)
        {
            
        }
    }
}