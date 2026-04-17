using Shared.ApiClient.Implementations;
using Shared.ApiClient.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.ApiClient.Extensions
{
    public static class ApiClientExtensions
    {
        /// <summary>
        /// Registra todos los ApiClients en el contenedor DI
        /// </summary>
        public static IServiceCollection AddApiClients(this IServiceCollection services, string baseUrl)
        {
            // Registrar HttpClient configurado
            services.AddHttpClient("FamilyStoreAPI", client =>
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            // Registrar cada ApiClient específico
            services.AddScoped<IItemsApiClient, ItemsApiClient>();
            //services.AddScoped<ICategoriasApiClient, CategoriasApiClient>();
            //services.AddScoped<IUsuariosApiClient, UsuariosApiClient>();           

            return services;
        }

        /// <summary>
        /// Método de extensión para usar HttpClientFactory
        /// </summary>
        public static IServiceCollection AddApiClientsWithFactory(this IServiceCollection services, string baseUrl)
        {
            services.AddHttpClient<ItemsApiClient>(client =>
            {
                client.BaseAddress = new Uri(baseUrl);
            });

            //services.AddHttpClient<CategoriasApiClient>(client =>
            //{
            //    client.BaseAddress = new Uri(baseUrl);
            //});

            services.AddScoped<IItemsApiClient>(sp => sp.GetRequiredService<ItemsApiClient>());
           // services.AddScoped<ICategoriasApiClient>(sp => sp.GetRequiredService<CategoriasApiClient>());

            return services;
        }
    }
}
