using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetEquipesByTournoiIdUseCase : IGetEquipesByTournoiIdUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    public GetEquipesByTournoiIdUseCase(IEquipeRepo equipeRepo)
    {
        _equipeRepo = equipeRepo;
    }
    public async Task<List<EquipeDto>> Execute(int tournoiId)
    {
        var equipes = await _equipeRepo.GetByTournoiId(tournoiId);
        if (equipes == null || equipes.Count == 0)
        {
            throw new NotFoundException("Aucune équipe trouvée pour ce tournoi.");
        }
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
