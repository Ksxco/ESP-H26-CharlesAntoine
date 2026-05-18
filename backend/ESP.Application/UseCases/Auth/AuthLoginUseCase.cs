using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.Interfaces;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace ESP.Application.UseCases;

public class AuthLoginUseCase : IAuthLoginUseCase
{
    private readonly IAuthRepo _loginRepository;
    private readonly IValidator<AuthDto> _validator;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly IRefreshTokenProvider _refreshTokenProvider;

    public AuthLoginUseCase(
        IAuthRepo loginRepository, 
        IValidator<AuthDto> validator, 
        IPasswordHasher<Utilisateur> passwordHasher, 
        IAccessTokenProvider accessTokenProvider, 
        IRefreshTokenProvider refreshTokenProvider
    )
    {
        _loginRepository = loginRepository;
        _validator = validator;
        _passwordHasher = passwordHasher;
        _accessTokenProvider = accessTokenProvider;
        _refreshTokenProvider = refreshTokenProvider;
    }

    public async Task<AuthRefresh> Execute(string email, string motDePasse)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(new AuthDto { Courriel = email, MotDePasse = motDePasse });
        if (!validationResult.IsValid)
        {
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        // Authentifier l'utilisateur
        var existingUser = await _loginRepository.FindByEmail(email);
        if (existingUser == null)
        {
            throw new UnauthorizedException("L'utilisateur avec le courriel spécifié n'existe pas.");
        }

        // Vérifier le mot de passe
        
        var verifiedAuth = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.MotDePasse, motDePasse);
        if (verifiedAuth == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException("Email ou mot de passe incorrect.");
        }

        string accessToken = _accessTokenProvider.CreateToken(existingUser);
        string refreshToken = _refreshTokenProvider.Generate();

        existingUser.RefreshToken = refreshToken;
        existingUser.RefreshTokenExpiration = DateTime.UtcNow.AddDays(1);

        await _loginRepository.SaveRefreshToken(existingUser);

        return new AuthRefresh {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}