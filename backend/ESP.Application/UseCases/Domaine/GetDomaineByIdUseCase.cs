using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetDomaineByIdUseCase : IGetDomaineByIdUseCase
{
    private readonly IDomaineRepo _domaineRepo;
    private readonly ILogger<GetDomaineByIdUseCase> _logger;
    public GetDomaineByIdUseCase(IDomaineRepo domaineRepo, ILogger<GetDomaineByIdUseCase> logger)
    {
        _domaineRepo = domaineRepo;
        _logger = logger;
    }
    public async Task<DomaineDto> Execute(int id)
    {
        var domaine = await _domaineRepo.GetDomaineById(id);
        if (domaine == null)
        {
            _logger.LogError($"Le domaine avec l'id {id} n'a pas été trouvé");
            throw new NotFoundException("Domaine non trouvé");
        }
        _logger.LogInformation($"Domaine avec l'id {id} a été obtenu");
        return new DomaineDto
        {
            Id = domaine.Id,
            Domaine = domaine.Domaine1
        };
    }
}
