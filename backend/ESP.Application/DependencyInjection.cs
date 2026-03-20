using ESP.Application.Entities;
using ESP.Application.UseCase;
using ESP.Application.UseCases.Tournoi.Interfaces;
using ESP.Application.UseCases.Equipe.Interfaces;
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
        services.AddScoped<IAuthLoginUseCase, AuthLoginUseCase>();
        services.AddScoped<ICreateUtilisateurUseCase, CreateUtilisateurUseCase>();
        services.AddScoped<ICreateTournoiUseCase, CreateTournoiUseCase>();
        services.AddScoped<IGetAllFormatsUseCase, GetAllFormatsUseCase>();

        services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();

        return services;
    }
}