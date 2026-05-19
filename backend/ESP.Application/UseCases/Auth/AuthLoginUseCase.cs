using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.Interfaces;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class AuthLoginUseCase : IAuthLoginUseCase
{
    private readonly IAuthRepo _loginRepository;
    private readonly IValidator<AuthDto> _validator;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly IRefreshTokenProvider _refreshTokenProvider;
    private readonly ILogger<AuthLoginUseCase> _logger;

    public AuthLoginUseCase(
        IAuthRepo loginRepository, 
        IValidator<AuthDto> validator, 
        IPasswordHasher<Utilisateur> passwordHasher, 
        IAccessTokenProvider accessTokenProvider, 
        IRefreshTokenProvider refreshTokenProvider,
        ILogger<AuthLoginUseCase> logger
    )
    {
        _loginRepository = loginRepository;
        _validator = validator;
        _passwordHasher = passwordHasher;
        _accessTokenProvider = accessTokenProvider;
        _refreshTokenProvider = refreshTokenProvider;
        _logger = logger;
    }

    public async Task<AuthRefresh> Execute(string email, string motDePasse)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(new AuthDto { Courriel = email, MotDePasse = motDePasse });
        if (!validationResult.IsValid)
        {
            _logger.LogError("Des erreurs de validation sont survenues");
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        // Authentifier l'utilisateur
        var existingUser = await _loginRepository.FindByEmail(email);
        if (existingUser == null)
        {
            _logger.LogError($"Utilisateur non existant avec le courriel : {email}");
            throw new UnauthorizedException("L'utilisateur avec le courriel spécifié n'existe pas.");
        }

        // Vérifier le mot de passe
        
        var verifiedAuth = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.MotDePasse, motDePasse);
        if (verifiedAuth == PasswordVerificationResult.Failed)
        {
            _logger.LogError($"Email ou mot de passe incorrect avec le courriel : {email}");
            throw new UnauthorizedException("Email ou mot de passe incorrect.");
        }

        string accessToken = _accessTokenProvider.CreateToken(existingUser);
        string refreshToken = _refreshTokenProvider.Generate();
        _logger.LogInformation("Les tokens ont été générés");

        existingUser.RefreshToken = refreshToken;
        existingUser.RefreshTokenExpiration = DateTime.UtcNow.AddDays(1);

        await _loginRepository.SaveRefreshToken(existingUser);
        _logger.LogInformation($"Le refresh token est enregistré pour l'utilisateur : {existingUser.NomUtilisateur}");

        return new AuthRefresh {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}