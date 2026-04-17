using Datos.Data;
using Entidades.Entities.Catalogo;
using Entidades.Interfaces;

namespace Datos.Repositories
{
    public class TagRepository : SimpleCrudRepository<Tag>, ITagRepository
    { 
        public TagRepository(AppDbContext context):base(context, context.Tags)
        {
            
        }
    }
}