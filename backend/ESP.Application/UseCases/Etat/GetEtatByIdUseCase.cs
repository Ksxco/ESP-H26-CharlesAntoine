using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetEtatByIdUseCase : IGetEtatByIdUseCase
{
    private readonly IEtatRepo _etatRepo;
    private readonly ILogger<GetEtatByIdUseCase> _logger;
    public GetEtatByIdUseCase(IEtatRepo etatRepo, ILogger<GetEtatByIdUseCase> logger)
    {
        _etatRepo = etatRepo;
        _logger = logger;
    }
    public async Task<EtatDto> Execute(int id)
    {
        var etat = await _etatRepo.GetEtatById(id);
        if (etat == null)
        {
            _logger.LogError($"L'état avec l'id {id} n'a pas été trouvé");
            throw new NotFoundException("État non trouvé");
        }
        _logger.LogInformation($"État avec l'id {id} a été obtenu");
        return new EtatDto
        {
            Id = etat.Id,
            Etat = etat.Etat1
        };
    }
}
