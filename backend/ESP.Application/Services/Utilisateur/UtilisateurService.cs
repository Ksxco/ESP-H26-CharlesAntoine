using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Exceptions;
using ESP.Domain.Interfaces.Repositories;
using System.Security.Authentication;
using Microsoft.AspNetCore.Identity;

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
            return new UtilisateurDto
            {
                NomUtilisateur = user.NomUtilisateur,
                Courriel = user.Courriel,
                MotDePasse = user.MotDePasse,
                Nom = user.Nom,
                Prenom = user.Prenom,
                Adresse = user.Adresse ?? string.Empty,
                Ville = user.Ville ?? string.Empty,
                Province = user.Province ?? string.Empty,
                Telephone = user.Telephone ?? string.Empty
            };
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
        var hashPassword = HashPassword(utilisateurDto.MotDePasse);
        var newUser = new Entities.Utilisateur
        {
            NomUtilisateur = utilisateurDto.NomUtilisateur,
            Courriel = utilisateurDto.Courriel,
            MotDePasse = hashPassword,
            Nom = utilisateurDto.Nom,
            Prenom = utilisateurDto.Prenom,
            Adresse = utilisateurDto.Adresse,
            Ville = utilisateurDto.Ville,
            Province = utilisateurDto.Province,
            Telephone = utilisateurDto.Telephone
        };
        var createdUser = await _utilisateurRepo.Add(newUser);
        return new UtilisateurDto
        {
            NomUtilisateur = createdUser.NomUtilisateur,
            Courriel = createdUser.Courriel,
            MotDePasse = createdUser.MotDePasse,
            Nom = createdUser.Nom,
            Prenom = createdUser.Prenom,
            Adresse = createdUser.Adresse ?? string.Empty,
            Ville = createdUser.Ville ?? string.Empty,
            Province = createdUser.Province ?? string.Empty,
            Telephone = createdUser.Telephone ?? string.Empty
        };
    }
}
