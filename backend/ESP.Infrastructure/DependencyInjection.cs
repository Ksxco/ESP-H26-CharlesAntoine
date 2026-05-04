using ESP.Application.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure.Provider;
using ESP.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
            ));

        services.AddScoped<IUtilisateurRepo, UtilisateurRepo>();
        services.AddScoped<IAuthRepo, AuthRepo>();
        services.AddScoped<ITournoiRepo, TournoiRepo>();
        services.AddScoped<IEquipeRepo, EquipeRepo>();
        services.AddScoped<IDisciplineRepo, DisciplineRepo>();
        services.AddScoped<IDomaineRepo, DomaineRepo>();
        services.AddScoped<IEtatRepo, EtatRepo>();
        services.AddScoped<IFormatRepo, FormatRepo>();

        // cette ligne ajoute les providers et definit les configurations pour le token
        services.AddScoped<IAccessTokenProvider, AccessTokenProvider>();
        services.AddScoped<IRefreshTokenProvider, RefreshTokenProvider>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"])),
                    ClockSkew = TimeSpan.Zero
                };
            });

        return services;
    }
}