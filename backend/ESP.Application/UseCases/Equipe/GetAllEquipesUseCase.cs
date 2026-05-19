using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetAllEquipesUseCase : IGetAllEquipesUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly ILogger<GetAllEquipesUseCase> _logger;

    public GetAllEquipesUseCase(IEquipeRepo equipeRepo, ILogger<GetAllEquipesUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _logger = logger;
    }

    public async Task<List<EquipeDto>> Execute()
    {
        var equipes = await _equipeRepo.GetAll();
        _logger.LogInformation("Les équipes ont été récupérées");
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
