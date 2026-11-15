using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Teisti.Infrastructure.Database;

namespace Teisti.API.Test.Configuration;

public sealed class ApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static string ConnectionString =>
        "Host=localhost;Port=5432;Database=db_teisti_test;Username=postgres;Password=postgres";

    public async ValueTask InitializeAsync()
    {
        await ExecuteDbAction(async context =>
        {
            await context.Database.EnsureDeletedAsync();
            await context.Database.MigrateAsync();
        });
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(ConnectionString)
                    .UseSnakeCaseNamingConvention());
        });
    }

    internal async Task ExecuteDbAction(Func<ApplicationDbContext, Task> action)
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await action.Invoke(dbContext);
        await dbContext.SaveChangesAsync();
    }
}
