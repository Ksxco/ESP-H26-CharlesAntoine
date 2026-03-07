using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class RegisterUseCase : IRegisterUseCase
{
    private readonly IUtilisateurRepo _utilisateurRepository;
    private readonly IValidator<UtilisateurDto> _validator;

    public RegisterUseCase(IUtilisateurRepo utilisateurRepository, IValidator<UtilisateurDto> validator)
    {
        _utilisateurRepository = utilisateurRepository;
        _validator = validator;
    }

    public async Task<UtilisateurDto> Execute(UtilisateurDto utilisateurDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(utilisateurDto);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        // Convertir le DTO en entité, enregistrer l'utilisateur et retourner le DTO résultant
        var utilisateur = UtilisateurMapping.ToEntity(utilisateurDto);
        Utilisateur savedUtilisateur = await _utilisateurRepository.Add(utilisateur);
        return UtilisateurMapping.ToDto(savedUtilisateur);
    }
}
