using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class CreateTournoiUseCase : ICreateTournoiUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly IValidator<CreateUpdateTournoiDto> _validator;
    private readonly ILogger<CreateTournoiUseCase> _logger;

    public CreateTournoiUseCase(ITournoiRepo tournoiRepository, IValidator<CreateUpdateTournoiDto> validator, ILogger<CreateTournoiUseCase> logger)
    {
        _tournoiRepo = tournoiRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<CreateUpdateTournoiDto> Execute(CreateUpdateTournoiDto createTournoiDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(createTournoiDto);
        if (!validationResult.IsValid)
        {
            _logger.LogError("Des erreurs de validation sont survenues");
            throw new ValidationException(validationResult.Errors);
        }
        // Convertir le DTO en entité, enregistrer le tournoi et retourner le DTO résultant
        _logger.LogInformation("Le tournoi a été créé");
        return await _tournoiRepo.Create(TournoiMapping.ToEntityCreate(createTournoiDto))
            .ContinueWith(task => TournoiMapping.ToDtoCreate(task.Result));
    }
}