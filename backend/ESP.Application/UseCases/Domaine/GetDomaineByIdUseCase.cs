using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetDomaineByIdUseCase : IGetDomaineByIdUseCase
{
    private readonly IDomaineRepo _domaineRepo;
    public GetDomaineByIdUseCase(IDomaineRepo domaineRepo)
    {
        _domaineRepo = domaineRepo;
    }
    public async Task<DomaineDto> Execute(int id)
    {
        var domaine = await _domaineRepo.GetDomaineById(id);
        if (domaine == null)
        {
            throw new NotFoundException("Domaine non trouvé");
        }
        return new DomaineDto
        {
            Id = domaine.Id,
            Domaine = domaine.Domaine1
        };
    }
}
