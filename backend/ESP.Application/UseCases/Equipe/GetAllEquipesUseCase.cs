using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCases.Equipe.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;

namespace ESP.Application.UseCases;

public class GetAllEquipesUseCase : IGetAllEquipesUseCase
{
    private readonly IEquipeRepo _equipeRepo;

    public GetAllEquipesUseCase(IEquipeRepo equipeRepo)
    {
        _equipeRepo = equipeRepo;
    }

    public async Task<List<EquipeDto>> Execute()
    {
        var equipes = await _equipeRepo.GetAll();
        return equipes.Select(e => new EquipeDto
        {
            Id = e.Id,
            NomEquipe = e.NomEquipe,
            Description = e.Description ?? string.Empty,
            Logo = e.Logo ?? string.Empty,
            CapitaineId = e.CapitaineId,
            DomaineId = e.DomaineId
        }).ToList();
    }
}
