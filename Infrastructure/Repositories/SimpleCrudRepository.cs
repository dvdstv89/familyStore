using Datos.Data;
using Entidades.Entities;
using Microsoft.EntityFrameworkCore;

namespace Datos.Repositories
{
    public class SimpleCrudRepository<T> where T : class, MyEntity
    {
        protected readonly AppDbContext context;
        protected readonly DbSet<T> dbset;

        public SimpleCrudRepository(AppDbContext context, DbSet<T> dbset)
        {
            this.context = context;
            this.dbset = dbset;
        }       

        public async virtual Task<List<T>> GetAllAsync()
        {
            return await dbset.ToListAsync();
        }

        public async virtual Task<T?> GetByIdAsync(int id)
        {
            return await dbset
               .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async virtual Task AddAsync(T entity)
        {
            await dbset.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async virtual Task UpdateAsync(T entity)
        {
            dbset.Update(entity);
            await context.SaveChangesAsync();
        }

        public async virtual Task DeleteAsync(T entity)
        {            
            dbset.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}