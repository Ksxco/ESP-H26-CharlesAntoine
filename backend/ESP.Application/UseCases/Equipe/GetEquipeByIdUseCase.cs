using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetEquipeByIdUseCase : IGetEquipeByIdUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    public GetEquipeByIdUseCase(IEquipeRepo equipeRepo)
    {
        _equipeRepo = equipeRepo;
    }
    public async Task<EquipeDto> Execute(int id)
    {
        var equipe = await _equipeRepo.GetById(id);
        if (equipe == null)
        {
            throw new NotFoundException("Equipe non trouvée");
        }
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
