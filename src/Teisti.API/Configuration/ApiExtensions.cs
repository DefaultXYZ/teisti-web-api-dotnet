using Teisti.API.Features.Categories;
using Teisti.API.Features.Products;
using Teisti.API.Providers;
using Teisti.API.Repositories;

namespace Teisti.API.Configuration;

public static class ApiExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddEndpoints()
        {
            return services;
        }

        public IServiceCollection AddFeatures()
        {
            return services
                .AddCategories()
                .AddProducts();
        }

        public IServiceCollection AddProviders()
        {
            return services
                .AddSingleton<IIdProvider, IdProvider>();
        }

        public IServiceCollection AddRepositories()
        {
            return services
                .AddScoped<IProductsRepository, ProductsRepository>()
                .AddScoped<ICategoryRepository, CategoryRepository>();
        }
    }

    public static void SetupSwagger(this WebApplication app)
    {
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Teisti API v1"));
        app.Lifetime.ApplicationStarted.Register(() =>
        {
            foreach (var url in app.Urls)
            {
                app.Logger.LogInformation("Swagger UI: {url}/swagger", url);
            }
        });
    }
}
