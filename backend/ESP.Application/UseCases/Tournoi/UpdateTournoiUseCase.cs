using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class UpdateTournoiUseCase : IUpdateTournoiUseCase
{
    public readonly ITournoiRepo _tournoiRepo;
    private readonly IValidator<CreateUpdateTournoiDto> _validator;
    private readonly ILogger<UpdateTournoiUseCase> _logger;
    public UpdateTournoiUseCase(ITournoiRepo tournoiRepo, IValidator<CreateUpdateTournoiDto> validator, ILogger<UpdateTournoiUseCase> logger)
    {
        _tournoiRepo = tournoiRepo;
        _validator = validator;
        _logger = logger;
    }
    public async Task<CreateUpdateTournoiDto> Execute(CreateUpdateTournoiDto updateTournoiDto)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(updateTournoiDto);
        if (!validationResult.IsValid)
        {
            _logger.LogError("Des erreurs de validation sont survenues");
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }
        var tournoi = await _tournoiRepo.GetById(updateTournoiDto.Id);
        if (tournoi == null)
        {
            _logger.LogError("Aucun tournoi trouvée avec l'ID spécifié.");
            throw new NotFoundException("Aucun tournoi trouvé avec l'ID spécifié.");
        }
        _logger.LogInformation("Le tournoi a été récupéré");
        var updatedTournoi = TournoiMapping.ToEntityUpdate(updateTournoiDto);
        var returnedTournoi = await _tournoiRepo.Update(updatedTournoi);
        _logger.LogInformation("Le tournoi a été modifié");
        return TournoiMapping.ToDtoUpdate(returnedTournoi);
    }
}
