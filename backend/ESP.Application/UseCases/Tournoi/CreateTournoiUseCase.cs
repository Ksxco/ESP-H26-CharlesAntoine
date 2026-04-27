using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCases;

public class CreateTournoiUseCase : ICreateTournoiUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly IValidator<CreateUpdateTournoiDto> _validator;

    public CreateTournoiUseCase(ITournoiRepo tournoiRepository, IValidator<CreateUpdateTournoiDto> validator)
    {
        _tournoiRepo = tournoiRepository;
        _validator = validator;
    }

    public async Task<CreateUpdateTournoiDto> Execute(CreateUpdateTournoiDto createTournoiDto)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(createTournoiDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        // Convertir le DTO en entité, enregistrer le tournoi et retourner le DTO résultant
        return await _tournoiRepo.Create(TournoiMapping.ToEntityCreate(createTournoiDto))
            .ContinueWith(task => TournoiMapping.ToDtoCreate(task.Result));
    }
}