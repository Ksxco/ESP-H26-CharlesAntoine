using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetEquipesByTournoiIdUseCase : IGetEquipesByTournoiIdUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly ILogger<GetEquipesByTournoiIdUseCase> _logger;
    public GetEquipesByTournoiIdUseCase(IEquipeRepo equipeRepo, ILogger<GetEquipesByTournoiIdUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _logger = logger;
    }
    public async Task<List<EquipeDto>> Execute(int tournoiId)
    {
        var equipes = await _equipeRepo.GetByTournoiId(tournoiId);
        if (equipes == null)
        {
            _logger.LogError("Erreur lors de la récupération des équipes pour le tournoi");
            throw new NotFoundException("Erreur lors de la récupération des équipes pour le tournoi");
        }
        if (equipes.Count == 0)
        {
            _logger.LogInformation($"Aucune équipe est inscrite. Création d'une nouvelle liste");
            return new List<EquipeDto>();
        }
        _logger.LogInformation($"Les équipes avec l'id du tournoi {tournoiId} ont été obtenues");
        return equipes.Select(equipe => new EquipeDto
        {
            Id = equipe.Id,
            NomEquipe = equipe.NomEquipe,
            Description = equipe.Description ?? string.Empty,
            Logo = equipe.Logo ?? string.Empty,
            CapitaineId = equipe.CapitaineId,
            DomaineId = equipe.DomaineId
        }).ToList();
    }
}
