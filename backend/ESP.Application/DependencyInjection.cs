using ESP.Application.Entities;
using ESP.Application.UseCases;
using ESP.Application.UseCases.Interfaces;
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
        services.AddScoped<IAuthLogoutUseCase, AuthLogoutUseCase>();
        services.AddScoped<IAuthRefreshUseCase, AuthRefreshUseCase>();

        services.AddScoped<ICreateEquipeUseCase, CreateEquipeUseCase>();
        services.AddScoped<ICreateTournoiUseCase, CreateTournoiUseCase>();
        services.AddScoped<ICreateUtilisateurUseCase, CreateUtilisateurUseCase>();

        services.AddScoped<IUpdateEquipeUseCase, UpdateEquipeUseCase>();
        services.AddScoped<IUpdateTournoiUseCase, UpdateTournoiUseCase>();

        services.AddScoped<IDeleteEquipeUseCase, DeleteEquipeUseCase>();
        services.AddScoped<IDeleteTournoiUseCase, DeleteTournoiUseCase>();

        services.AddScoped<IRegisterTournoiUseCase, RegisterTournoiUseCase>();
        services.AddScoped<IGenerateBracketUseCase, GenerateBracketUseCase>();

        services.AddScoped<IGetAllDisciplinesUseCase, GetAllDisciplinesUseCase>();
        services.AddScoped<IGetAllDomainesUseCase, GetAllDomainesUseCase>();
        services.AddScoped<IGetAllEquipesUseCase, GetAllEquipesUseCase>();
        services.AddScoped<IGetAllEtatsUseCase, GetAllEtatsUseCase>();
        services.AddScoped<IGetAllFormatsUseCase, GetAllFormatsUseCase>();
        services.AddScoped<IGetAllTournoisUseCase, GetAllTournoisUseCase>();

        services.AddScoped<IGetEquipeByIdUseCase, GetEquipeByIdUseCase>();
        services.AddScoped<IGetEquipesByUserIdUseCase, GetEquipesByUserIdUseCase>();
        services.AddScoped<IGetEquipesByTournoiIdUseCase, GetEquipesByTournoiIdUseCase>();
        services.AddScoped<IGetTournoiByIdUseCase, GetTournoiByIdUseCase>();

        services.AddScoped<IGetDisciplineByIdUseCase, GetDisciplineByIdUseCase>();
        services.AddScoped<IGetDomaineByIdUseCase, GetDomaineByIdUseCase>();
        services.AddScoped<IGetEtatByIdUseCase, GetEtatByIdUseCase>();
        services.AddScoped<IGetFormatByIdUseCase, GetFormatByIdUseCase>();


        services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();

        return services;
    }
}