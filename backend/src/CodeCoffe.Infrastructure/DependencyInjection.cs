using CodeCoffe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CodeCoffe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<CodeCoffeDbContext>(options =>
            options.UseNpgsql(connectionString, b => b.MigrationsAssembly(typeof(CodeCoffeDbContext).Assembly.FullName)));

        // SignalR and Redis setup
        services.AddSignalR().AddStackExchangeRedis(configuration.GetConnectionString("Redis") ?? "localhost:6379");

        return services;
    }
}
