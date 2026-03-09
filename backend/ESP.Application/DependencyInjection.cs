using ESP.Application.Service;
using ESP.Application.UseCase;
using FluentValidation;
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
        services.AddScoped<IRegisterUseCase, RegisterUseCase>();

        return services;
    }
}