using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetEquipesByUserIdUseCase : IGetEquipesByUserIdUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly ILogger<GetEquipesByUserIdUseCase> _logger;
    public GetEquipesByUserIdUseCase(IEquipeRepo equipeRepo, ILogger<GetEquipesByUserIdUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _logger = logger;
    }
    public async Task<List<EquipeDto>> Execute(int userId)
    {
        var equipes = await _equipeRepo.GetByUserId(userId);
        if (equipes == null)
        {
            _logger.LogError($"Aucune équipe pour l'usager. Création d'une nouvelle liste");
            return new List<EquipeDto>();
        }
        _logger.LogInformation($"Les équipes avec l'id du user {userId} ont été obtenues");
        return equipes.Select(e => new EquipeDto
        {
            Id = e.Id,
            NomEquipe = e.NomEquipe,
            Description = e.Description != null ? e.Description : string.Empty,
            Logo = e.Logo != null ? e.Logo : string.Empty,
            CapitaineId = e.CapitaineId,
            DomaineId = e.DomaineId
        }).ToList();
    }
}
