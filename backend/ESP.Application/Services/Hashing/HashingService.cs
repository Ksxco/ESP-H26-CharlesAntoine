using ESP.Application.DTOS.Auth;
using ESP.Application.Exceptions;
using ESP.Application.Service.Auth;
using ESP.Domain.Interfaces.Repositories;
using System.Security.Authentication;
using Microsoft.AspNetCore.Identity;

namespace ESP.Application.Services.Hashing;

public class HashingService : IHashingService
{
    private readonly IUtilisateurRepo _utilisateurRepo;
    public HashingService(IUtilisateurRepo utilisateurRepo)
    {
        _utilisateurRepo = utilisateurRepo;
    }
    
    public async Task<AuthDto> HashPassword(string motDePasse)
    {
        var hashPassword = new PasswordHasher<Entities.Utilisateur>().HashPassword(null, motDePasse);
        return new AuthDto
        {
            MotDePasse = hashPassword.ToString(),
        };
    }

    public async Task<bool> VerifyPassword(string motDePasse, string hashMotDePasse)
    {
        var result = new PasswordHasher<Entities.Utilisateur>().VerifyHashedPassword(null, hashMotDePasse, motDePasse);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new AuthenticationException("Mot de passe incorrect.");
        }
        return result == PasswordVerificationResult.Success;
    }
}
