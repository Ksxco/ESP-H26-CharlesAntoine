using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCases.Equipe.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;

namespace ESP.Application.UseCase;

public class CreateEquipeUseCase : ICreateEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly IValidator<EquipeDto> _validator;

    public CreateEquipeUseCase(IEquipeRepo equipeRepo, IValidator<EquipeDto> validator)
    {
        _equipeRepo = equipeRepo;
        _validator = validator;
    }

    public async Task<EquipeDto> Execute(EquipeDto equipeDto)
    {
        // Valider les données d'entrée
        var validationResult = await _validator.ValidateAsync(equipeDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        // Créer l'équipe dans le repo et retourner le résultat
        return await _equipeRepo.Create(EquipeMapping.ToEntity(equipeDto))
            .ContinueWith(task => EquipeMapping.ToDto(task.Result));
    }
}
