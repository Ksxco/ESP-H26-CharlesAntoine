using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCases;

public class UpdateEquipeUseCase : IUpdateEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly IValidator<CreateUpdateEquipeDto> _validator;
    public UpdateEquipeUseCase(IEquipeRepo equipeRepo, IValidator<CreateUpdateEquipeDto> validator)
    {
        _equipeRepo = equipeRepo;
        _validator = validator;
    }

    public async Task<CreateUpdateEquipeDto> Execute(CreateUpdateEquipeDto updateEquipeDto)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(updateEquipeDto);
        if (!validationResult.IsValid)
        {
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }
        var equipe = await _equipeRepo.GetById(updateEquipeDto.Id);
        if (equipe == null)
        {
            throw new NotFoundException("Aucune équipe trouvée avec l'ID spécifié.");
        }
        var updatedEquipe = EquipeMapping.ToEntityUpdate(updateEquipeDto);
        var returnedEquipe = await _equipeRepo.Update(updatedEquipe);
        return EquipeMapping.ToDtoUpdate(returnedEquipe);
        
    }
}
