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
        if (equipes == null)
        {
            throw new NotFoundException("Erreur lors de la récupération des équipes pour le tournoi");
        }
        if (equipes.Count == 0)
        {
            return new List<EquipeDto>();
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
