using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class UpdateEquipeUseCase : IUpdateEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly IValidator<CreateUpdateEquipeDto> _validator;
    private readonly ILogger<UpdateEquipeUseCase> _logger;
    public UpdateEquipeUseCase(IEquipeRepo equipeRepo, IValidator<CreateUpdateEquipeDto> validator, ILogger<UpdateEquipeUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _validator = validator;
        _logger = logger;
    }

    public async Task<CreateUpdateEquipeDto> Execute(CreateUpdateEquipeDto updateEquipeDto)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(updateEquipeDto);
        if (!validationResult.IsValid)
        {
            _logger.LogError("Des erreurs de validation sont survenues");
            throw new Exceptions.Type.ValidationException(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }
        var equipe = await _equipeRepo.GetById(updateEquipeDto.Id);
        if (equipe == null)
        {
            _logger.LogError("Aucune équipe trouvée avec l'ID spécifié.");
            throw new NotFoundException("Aucune équipe trouvée avec l'ID spécifié.");
        }
        _logger.LogInformation("L'équipe a été récupérée");
        var updatedEquipe = EquipeMapping.ToEntityUpdate(updateEquipeDto);
        var returnedEquipe = await _equipeRepo.Update(updatedEquipe);
        _logger.LogInformation("L'équipe a été modifiée");
        return EquipeMapping.ToDtoUpdate(returnedEquipe);
        
    }
}
