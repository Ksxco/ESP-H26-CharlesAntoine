using ESP.Application.DTOS.Tournoi;
using ESP.Application.Entities;
using ESP.Application.UseCases.Tournoi.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class CreateTournoiUseCase : ICreateTournoiUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly IValidator<TournoiDto> _validator;

    public CreateTournoiUseCase(ITournoiRepo tournoiRepository, IValidator<TournoiDto> validator)
    {
        _tournoiRepo = tournoiRepository;
        _validator = validator;
    }

    public async Task<TournoiDto> Execute(TournoiDto tournoiDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(tournoiDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        // Convertir le DTO en entité, enregistrer le tournoi et retourner le DTO résultant
        return await _tournoiRepo.Create(TournoiMapping.ToEntity(tournoiDto))
            .ContinueWith(task => TournoiMapping.ToDto(task.Result));
    }
}