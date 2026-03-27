using ESP.Application.DTOS.Domaine;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetAllDomainesUseCase : IGetAllDomainesUseCase
{
    private readonly IDomaineRepo _domaineRepo;
    public GetAllDomainesUseCase(IDomaineRepo domaineRepo)
    {
        _domaineRepo = domaineRepo;
    }
    public async Task<List<DomaineDto>> Execute()
    {
        var domaines = await _domaineRepo.GetAllDomaines();
        return domaines.Select(d => new DomaineDto
        {
            Id = d.Id,
            Domaine = d.Domaine1,
        }).ToList();
    }
}
