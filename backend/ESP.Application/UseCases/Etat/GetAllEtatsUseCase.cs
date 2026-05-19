using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetAllEtatsUseCase : IGetAllEtatsUseCase
{
    private IEtatRepo _etatRepo;
    private ILogger<GetAllEtatsUseCase> _logger;
    public GetAllEtatsUseCase(IEtatRepo etatRepo, ILogger<GetAllEtatsUseCase> logger)
    {
        _etatRepo = etatRepo;
        _logger = logger;
    }

    public async Task<List<EtatDto>> Execute()
    {
        var etats = await _etatRepo.GetAllEtats();
        _logger.LogInformation("Les états ont été récupérés");
        return etats.Select(e => new EtatDto
        {
            Id = e.Id,
            Etat = e.Etat1
        }).ToList();
    }
}
