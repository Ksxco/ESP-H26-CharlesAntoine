using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetAllDomainesUseCase : IGetAllDomainesUseCase
{
    private readonly IDomaineRepo _domaineRepo;
    private readonly ILogger<GetAllDomainesUseCase> _logger;
    public GetAllDomainesUseCase(IDomaineRepo domaineRepo, ILogger<GetAllDomainesUseCase> logger)
    {
        _domaineRepo = domaineRepo;
        _logger = logger;
    }
    public async Task<List<DomaineDto>> Execute()
    {
        var domaines = await _domaineRepo.GetAllDomaines();
        _logger.LogInformation("Les domaines ont été récupérés");
        return domaines.Select(d => new DomaineDto
        {
            Id = d.Id,
            Domaine = d.Domaine1,
        }).ToList();
    }
}
