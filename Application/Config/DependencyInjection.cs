using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Negocio.Interfaces;
using Negocio.Mappings;
using Negocio.Services;
using System.Reflection;

namespace Negocio.Config
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Servicios
            services.AddScoped<IMonedaService, MonedaService>();
            services.AddScoped<ITagService, TagService>();
            services.AddScoped<IDefinicionAtributoService, DefinicionAtributoService>();
            services.AddScoped<IItemService, ItemService>();



            // 🔥 FLUENT VALIDATION - Registrar todos los validadores de Negocio
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // AutoMapper
            services.AddAutoMapper(typeof(MappingProfile));


            return services;
        }
    }
}