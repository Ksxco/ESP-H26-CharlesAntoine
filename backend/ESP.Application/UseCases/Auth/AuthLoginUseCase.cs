using ESP.Application.DTOS.Auth;
using ESP.Application.Entities;
using ESP.Application.Interfaces;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using System.Text.Json.Nodes;

namespace ESP.Application.UseCases;

public class AuthLoginUseCase : IAuthLoginUseCase
{
    private readonly IAuthRepo _loginRepository;
    private readonly IValidator<AuthDto> _validator;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;
    private readonly ITokenProvider _tokenProvider;

    public AuthLoginUseCase(IAuthRepo loginRepository, IValidator<AuthDto> validator, IPasswordHasher<Utilisateur> passwordHasher, ITokenProvider tokenProvider)
    {
        _loginRepository = loginRepository;
        _validator = validator;
        _passwordHasher = passwordHasher;
        _tokenProvider = tokenProvider;
    }

    public async Task<JsonObject> Execute(string email, string motDePasse)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(new AuthDto { Courriel = email, MotDePasse = motDePasse });
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Authentifier l'utilisateur
        var existingUser = await _loginRepository.FindByEmail(email);
        if (existingUser == null)
        {
            throw new UnauthorizedAccessException("L'utilisateur avec le courriel spécifié n'existe pas.");
        }

        // Vérifier le mot de passe
        var verifiedUser = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.MotDePasse, motDePasse);
        if (verifiedUser == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Email ou mot de passe incorrect.");
        }

        string token = _tokenProvider.CreateToken(existingUser);

        return new JsonObject
        {
            ["token"] = token,
            ["user"] = new JsonObject
            {
                ["id"] = existingUser.Id,
                ["username"] = existingUser.NomUtilisateur,
                ["isAdmin"] = existingUser.EstAdmin
            }
        };
    }
}