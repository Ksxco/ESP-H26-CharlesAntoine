using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class CreateEquipeUseCase : ICreateEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly IValidator<CreateUpdateEquipeDto> _validator;
    private readonly ILogger<CreateEquipeUseCase> _logger;

    public CreateEquipeUseCase(IEquipeRepo equipeRepo, IValidator<CreateUpdateEquipeDto> validator, ILogger<CreateEquipeUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _validator = validator;
        _logger = logger;
    }

    public async Task<CreateUpdateEquipeDto> Execute(CreateUpdateEquipeDto createEquipeDto, int userId)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(createEquipeDto);
        if (!validationResult.IsValid)
        {
            _logger.LogError("Des erreurs de validation sont survenues");
            throw new ValidationException(validationResult.Errors);
        }
        // Créer l'équipe dans le repo et retourner le résultat
        _logger.LogInformation("L'équipe a été créée");
        return await _equipeRepo.Create(EquipeMapping.ToEntityCreate(createEquipeDto), userId)
            .ContinueWith(task => EquipeMapping.ToDtoCreate(task.Result));
    }
}
