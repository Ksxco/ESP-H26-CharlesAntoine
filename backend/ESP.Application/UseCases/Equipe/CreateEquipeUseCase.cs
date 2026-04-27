using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCases;

public class CreateEquipeUseCase : ICreateEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly IValidator<CreateUpdateEquipeDto> _validator;

    public CreateEquipeUseCase(IEquipeRepo equipeRepo, IValidator<CreateUpdateEquipeDto> validator)
    {
        _equipeRepo = equipeRepo;
        _validator = validator;
    }

    public async Task<CreateUpdateEquipeDto> Execute(CreateUpdateEquipeDto createEquipeDto, int userId)
    {
        // Valider les données d'entrée
        ValidationResult validationResult = await _validator.ValidateAsync(createEquipeDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        // Créer l'équipe dans le repo et retourner le résultat
        return await _equipeRepo.Create(EquipeMapping.ToEntityCreate(createEquipeDto), userId)
            .ContinueWith(task => EquipeMapping.ToDtoCreate(task.Result));
    }
}
