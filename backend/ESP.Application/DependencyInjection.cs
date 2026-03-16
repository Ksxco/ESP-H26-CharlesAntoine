using ESP.Application.Entities;
using ESP.Application.UseCase;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace ESP.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // cette ligne ajoute les validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // cette ligne ajoute les use cases
        services.AddScoped<IAuthUseCase, AuthUseCase>();
        services.AddScoped<IUtilisateurUseCase, UtilisateurUseCase>();
        services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();

        return services;
    }
}