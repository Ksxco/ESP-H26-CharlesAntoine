using ESP.Application.DTOS.Auth;
using ESP.Application.Exceptions;
using ESP.Application.Service.Auth;
using ESP.Domain.Interfaces.Repositories;
using System.Security.Authentication;

namespace ESP.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IUtilisateurRepo _utilisateurRepo;
    public AuthService(IUtilisateurRepo utilisateurRepo)
    {
        _utilisateurRepo = utilisateurRepo;
    }
    public async Task<AuthDto> Login(string email, string motDePasse)
    {
        var user = await _utilisateurRepo.FindByEmail(email);
        if (user != null && user.MotDePasse == motDePasse)
        {
            return new AuthDto
            {
                NomUtilisateur = user.NomUtilisateur,
                Courriel = user.Courriel,
                MotDePasse = user.MotDePasse
            };
        }
        throw new AuthenticationException("Email ou mot de passe incorrect.");
    }
}
