using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ESP.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                new MySqlServerVersion(new Version(8, 0, 45)),
                b =>
                {
                    b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    b.MigrationsHistoryTable("__EFMigrationsHistory");
                }
            ));

        services.AddScoped<IUtilisateurRepo, UtilisateurRepo>();
        services.AddScoped<IAuthRepo, AuthRepo>();


        return services;
    }
}