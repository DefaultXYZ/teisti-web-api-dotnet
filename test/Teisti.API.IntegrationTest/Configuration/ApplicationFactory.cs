using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Teisti.API.Database;

namespace Teisti.API.IntegrationTest.Configuration;

public sealed class ApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static string ConnectionString =>
        "Host=localhost;Port=5432;Database=db_teisti_test;Username=postgres;Password=postgres";

    public async ValueTask InitializeAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.ExecuteSqlAsync(
            $"""
             TRUNCATE TABLE categories,
                            products;
             """);
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(options =>
                options.UseNpgsql(ConnectionString)
                    .UseSnakeCaseNamingConvention());
        });
    }

    internal async Task ExecuteDbAction(Func<IApplicationDbContext, Task> action)
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        await action.Invoke(dbContext);
        await dbContext.ApplyChangesAsync();
    }
}
