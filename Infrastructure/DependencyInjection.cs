using Datos.Data;
using Datos.Repositories;
using Entidades.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Datos
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataInfractructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

            // ---------------------------
            // 🔧 REPOSITORIOS (PostgreSQL)
            // ---------------------------
            services.AddScoped<IMonedaRepository, MonedaRepository>();          
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IValorAtributoRepository, ValorAtributoRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<ICategoriaAtributoRepository, CategoriaAtributoRepository>();
            services.AddScoped<IDefinicionAtributoRepository, DefinicionAtributoRepository>();
            services.AddScoped<IItemRepository, ItemRepository>();           

            services.AddScoped<IStockRepository, StockRepository>();


            return services;
        }
    }
}
