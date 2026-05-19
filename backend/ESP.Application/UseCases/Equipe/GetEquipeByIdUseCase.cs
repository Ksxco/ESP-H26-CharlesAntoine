using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetEquipeByIdUseCase : IGetEquipeByIdUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly ILogger<GetEquipeByIdUseCase> _logger;
    public GetEquipeByIdUseCase(IEquipeRepo equipeRepo, ILogger<GetEquipeByIdUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _logger = logger;
    }
    public async Task<EquipeDto> Execute(int id)
    {
        var equipe = await _equipeRepo.GetById(id);
        if (equipe == null)
        {
            _logger.LogError($"L'équipe avec l'id {id} n'a pas été trouvée");
            throw new NotFoundException("Equipe non trouvée");
        }
        _logger.LogInformation($"L'équipe avec l'id {id} a été obtenue");
        return new EquipeDto
        {
            Id = equipe.Id,
            NomEquipe = equipe.NomEquipe,
            Description = equipe.Description != null ? equipe.Description : string.Empty,
            Logo = equipe.Logo != null ? equipe.Logo : string.Empty,
            CapitaineId = equipe.CapitaineId,
            DomaineId = equipe.DomaineId
        };
    }
}
