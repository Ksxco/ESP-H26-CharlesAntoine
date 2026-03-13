using ESP.Application.Entities;
using ESP.Application.Service;
using ESP.Application.UseCase;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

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