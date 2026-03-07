using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Exceptions;
using ESP.Domain.Interfaces.Repositories;
using System.Security.Authentication;
using Microsoft.AspNetCore.Identity;
using ESP.Application.Utilities.Hashing;

namespace ESP.Application.Services.Utilisateur;

public class UtilisateurService : IUtilisateurService
{
    private readonly IUtilisateurRepo _utilisateurRepo;
    public UtilisateurService(IUtilisateurRepo utilisateurRepo)
    {
        _utilisateurRepo = utilisateurRepo;
    }
    public async Task<UtilisateurDto> GetByEmail(string email)
    {
        var user = await _utilisateurRepo.FindByEmail(email);
        if (user != null)
        {
            return UtilisateurMapping.ToDto(user);
        }
        throw new AuthenticationException("Utilisateur non trouvé.");
    }

    public async Task<UtilisateurDto> Add(UtilisateurDto utilisateurDto)
    {
        var existingUser = await _utilisateurRepo.FindByEmail(utilisateurDto.Courriel);
        if (existingUser != null)
        {
            throw new TaskCanceledException("Un utilisateur avec cet email existe déjà.");
        }
        var newUser = UtilisateurMapping.ToEntity(utilisateurDto);
        newUser.MotDePasse = Hashing.HashPassword(newUser).MotDePasse;
        var createdUser = await _utilisateurRepo.Add(newUser);
        return UtilisateurMapping.ToDto(createdUser);
    }
}
