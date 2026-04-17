using Datos.Data;
using Entidades.Entities.Catalogo;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class CategoriaRepository : SimpleCrudRepository<Categoria>, ICategoriaRepository
    { 
        public CategoriaRepository(AppDbContext context):base(context, context.Categorias)
        {
            
        }
    }
}