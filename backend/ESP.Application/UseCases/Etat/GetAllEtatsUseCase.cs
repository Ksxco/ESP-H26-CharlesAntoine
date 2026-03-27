using ESP.Application.DTOS.Etat;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetAllEtatsUseCase : IGetAllEtatsUseCase
{
    private IEtatRepo _etatRepo;
    public GetAllEtatsUseCase(IEtatRepo etatRepo)
    {
        _etatRepo = etatRepo;
    }

    public async Task<List<EtatDto>> Execute()
    {
        var etats = await _etatRepo.GetAllEtats();
        return etats.Select(e => new EtatDto
        {
            Id = e.Id,
            Etat = e.Etat1
        }).ToList();
    }
}
