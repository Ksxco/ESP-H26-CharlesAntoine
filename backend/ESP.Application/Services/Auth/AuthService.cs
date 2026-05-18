using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.Service.Auth;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace ESP.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _authRepo;
    private readonly IPasswordHasher<string> _passwordHasher;
    private readonly IValidator<AuthDto> _validator;
    public AuthService(IAuthRepo authRepo, IPasswordHasher<string> passwordHasher, IValidator<AuthDto> validator)
    {
        _authRepo = authRepo;
        _passwordHasher = passwordHasher;
        _validator = validator;
    }
    public async Task<AuthDto> Login(string email, string motDePasse)
    {
        // Récupère l'utilisateur par email 
        var user = await _authRepo.FindByEmail(email);
        if (user != null)
        {
            // Vérifie le mot de passe avant de créer le DTO 
            user.MotDePasse = _passwordHasher.VerifyHashedPassword(email, user.MotDePasse, motDePasse) == PasswordVerificationResult.Success ? user.MotDePasse : "";
            if (user.MotDePasse != "")
            {
                return new AuthDto
                {
                    Courriel = user.Courriel,
                    MotDePasse = user.MotDePasse
                };
            }
        }
        throw new UnauthorizedException("Email ou mot de passe incorrect.");
    }
    public async Task<AuthDto> RefreshToken(string refreshToken)
    {
        var user = await _authRepo.FindByRefreshToken(refreshToken);
        if (user != null && user.RefreshTokenExpiration > DateTime.UtcNow)
        {
            return new AuthDto { Courriel = user.Courriel, MotDePasse = user.MotDePasse };
        }
        throw new UnauthorizedException("Jeton de rafraîchissement invalide ou expiré.");
    }
    public async Task Logout(string refreshToken)
    {
        var user = await _authRepo.FindByRefreshToken(refreshToken);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiration = null;
            await _authRepo.SaveRefreshToken(user);
        }
        else
        {
            throw new NotFoundException("Utilisateur non trouvé");
        }
    }
}