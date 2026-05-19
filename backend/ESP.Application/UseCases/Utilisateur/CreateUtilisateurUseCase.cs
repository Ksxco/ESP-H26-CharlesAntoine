using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class CreateUtilisateurUseCase : ICreateUtilisateurUseCase
{
    private readonly IUtilisateurRepo _utilisateurRepository;
    private readonly IValidator<CreateUtilisateurDto> _validator;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;
    private readonly ILogger<CreateUtilisateurUseCase> _logger;

    public CreateUtilisateurUseCase(IUtilisateurRepo utilisateurRepository,
      IValidator<CreateUtilisateurDto> validator,
      IPasswordHasher<Utilisateur> passwordHasher,
      ILogger<CreateUtilisateurUseCase> logger)
    {
        _utilisateurRepository = utilisateurRepository;
        _validator = validator;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(utilisateurDto);
        if (!validationResult.IsValid)
        {
            _logger.LogError("Des erreurs de validation sont survenues");
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }
            
        // Vérifier si le courriel existe déjà
        var existingUser = await _utilisateurRepository.FindByEmail(utilisateurDto.Courriel);
        if (existingUser != null)
        {
            _logger.LogError($"Un utilisateur avec le courriel '{utilisateurDto.Courriel}' existe déjà.");
            throw new ConflictException($"Un utilisateur avec le courriel '{utilisateurDto.Courriel}' existe déjà.");
        }
            
        // Hash du mot de passe
        utilisateurDto.MotDePasse = _passwordHasher.HashPassword(null, utilisateurDto.MotDePasse);
        _logger.LogInformation("Le mot de passe a été encrypté");
            
        // Convertir le DTO en entité, enregistrer l'utilisateur et retourner le DTO résultant
        var user = UtilisateurMapping.ToEntityCreate(utilisateurDto);
        _logger.LogInformation("L'utilisateur a été créé");
        return await _utilisateurRepository.Add(user).ContinueWith(task => UtilisateurMapping.ToDtoCreate(task.Result));
    }
}
