using ESP.Application.DTOS;
using ESP.Application.DTOS.Auth;
using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class AuthUseCase : IAuthUseCase
{
    private readonly IAuthRepo _loginRepository;
    private readonly IValidator<AuthDto> _validator;

    public AuthUseCase(IAuthRepo loginRepository, IValidator<AuthDto> validator)
    {
        _loginRepository = loginRepository;
        _validator = validator;
    }

    public async Task<AuthDto> Execute(string email, string motDePasse)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(new AuthDto { Courriel = email, MotDePasse = motDePasse });
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        // Authentifier l'utilisateur
        Utilisateur user = await _loginRepository.Login(email, motDePasse);
        if (user == null)
            throw new UnauthorizedAccessException("Courriel ou mot de passe incorrect.");
        var userDTO = AuthMapping.ToDto(user);
        return userDTO;
    }
}