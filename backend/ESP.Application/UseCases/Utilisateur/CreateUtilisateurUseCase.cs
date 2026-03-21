using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Entities;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace ESP.Application.UseCases;

public class CreateUtilisateurUseCase : ICreateUtilisateurUseCase
{
    private readonly IUtilisateurRepo _utilisateurRepository;
    private readonly IValidator<CreateUtilisateurDto> _validator;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;

    public CreateUtilisateurUseCase(IUtilisateurRepo utilisateurRepository, IValidator<CreateUtilisateurDto> validator, IPasswordHasher<Utilisateur> passwordHasher)
    {
        _utilisateurRepository = utilisateurRepository;
        _validator = validator;
        _passwordHasher = passwordHasher;
    }

    public async Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(utilisateurDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
            
        // Vérifier si le courriel existe déjà
        var existingUser = await _utilisateurRepository.FindByEmail(utilisateurDto.Courriel);
        if (existingUser != null)
        {
            throw new ValidationException($"Un utilisateur avec le courriel '{utilisateurDto.Courriel}' existe déjà.");
        }
            
        // Hash du mot de passe
        utilisateurDto.MotDePasse = _passwordHasher.HashPassword(null, utilisateurDto.MotDePasse);
        if (string.IsNullOrEmpty(utilisateurDto.MotDePasse))
        {
            throw new ValidationException("Erreur lors du hash du mot de passe.");
        }
            
        // Convertir le DTO en entité, enregistrer l'utilisateur et retourner le DTO résultant
        var user = UtilisateurMapping.ToEntityCreate(utilisateurDto);
        return await _utilisateurRepository.Add(user).ContinueWith(task => UtilisateurMapping.ToDtoCreate(task.Result));
    }
}
