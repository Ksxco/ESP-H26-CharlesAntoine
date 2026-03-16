using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCases.Equipe.Interfaces;
using FluentValidation;

namespace ESP.Application.UseCase;

public class EquipeUseCase : IEquipeUseCase
{
    private readonly IEquipeUseCase _equipeUseCase;
    private readonly IValidator<EquipeDto> _validator;

    public EquipeUseCase(IEquipeUseCase equipeUseCase, IValidator<EquipeDto> validator)
    {
        _equipeUseCase = equipeUseCase;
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
            
        return await _equipeUseCase.Execute(equipeDto);
    }
}
