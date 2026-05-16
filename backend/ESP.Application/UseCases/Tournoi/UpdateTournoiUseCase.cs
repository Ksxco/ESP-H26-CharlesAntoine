using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCases;

public class UpdateTournoiUseCase : IUpdateTournoiUseCase
{
    public readonly ITournoiRepo _tournoiRepo;
    private readonly IValidator<CreateUpdateTournoiDto> _validator;
    public UpdateTournoiUseCase(ITournoiRepo tournoiRepo, IValidator<CreateUpdateTournoiDto> validator)
    {
        _tournoiRepo = tournoiRepo;
        _validator = validator;
    }
    public async Task<CreateUpdateTournoiDto> Execute(CreateUpdateTournoiDto updateTournoiDto)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(updateTournoiDto);
        if (!validationResult.IsValid)
        {
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }
        var tournoi = await _tournoiRepo.GetById(updateTournoiDto.Id);
        if (tournoi == null)
        {
            throw new NotFoundException("Aucun tournoi trouvé avec l'ID spécifié.");
        }
        var updatedTournoi = TournoiMapping.ToEntityUpdate(updateTournoiDto);
        var returnedTournoi = await _tournoiRepo.Update(updatedTournoi);
        return TournoiMapping.ToDtoUpdate(returnedTournoi);
    }
}
