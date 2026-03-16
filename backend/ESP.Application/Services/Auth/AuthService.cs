using ESP.Application.DTOS.Auth;
using ESP.Application.Exceptions;
using ESP.Application.Service.Auth;
using ESP.Domain.Interfaces.Repositories;
using System.Security.Authentication;
using Microsoft.AspNetCore.Identity;

namespace ESP.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _authRepo;
    private readonly IPasswordHasher<string> _passwordHasher;
    public AuthService(IAuthRepo authRepo, IPasswordHasher<string> passwordHasher)
    {
        _authRepo = authRepo;
        _passwordHasher = passwordHasher;
    }
    public async Task<AuthDto> Login(string email, string motDePasse)
    {
        // Récupère l'utilisateur par email
        var user = await _authRepo.FindByEmail(email);
        if (user != null)
        {
            // Vérifie le mot de passe avant de créer le DTO
            user.MotDePasse = _passwordHasher.VerifyHashedPassword(email, user.MotDePasse, motDePasse) == PasswordVerificationResult.Success ? user.MotDePasse : "";
            if(user.MotDePasse != "")
                return new AuthDto {Courriel = user.Courriel, MotDePasse = user.MotDePasse };
        }
        throw new AuthenticationException("Email ou mot de passe incorrect.");
    }
}