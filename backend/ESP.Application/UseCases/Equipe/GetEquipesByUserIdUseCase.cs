using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetEquipesByUserIdUseCase : IGetEquipesByUserIdUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    public GetEquipesByUserIdUseCase(IEquipeRepo equipeRepo)
    {
        _equipeRepo = equipeRepo;
    }
    public async Task<List<EquipeDto>> Execute(int userId)
    {
        var equipes = await _equipeRepo.GetByUserId(userId);
        if (equipes == null)
        {
            return new List<EquipeDto>();
        }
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
