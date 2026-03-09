using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class UtilisateurUseCase : IUtilisateurUseCase
{
    private readonly IUtilisateurRepo _utilisateurRepository;
    private readonly IValidator<CreateUtilisateurDto> _validator;

    public UtilisateurUseCase(IUtilisateurRepo utilisateurRepository, IValidator<CreateUtilisateurDto> validator)
    {
        _utilisateurRepository = utilisateurRepository;
        _validator = validator;
    }

    public async Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(utilisateurDto);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        // Convertir le DTO en entité, enregistrer l'utilisateur et retourner le DTO résultant
        var user = UtilisateurMapping.ToEntityCreate(utilisateurDto);
        return await _utilisateurRepository.Add(user).ContinueWith(task => UtilisateurMapping.ToDtoCreate(task.Result));
    }
}
