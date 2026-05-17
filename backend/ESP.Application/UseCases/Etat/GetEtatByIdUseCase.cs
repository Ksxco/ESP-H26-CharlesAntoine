using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetEtatByIdUseCase : IGetEtatByIdUseCase
{
    private readonly IEtatRepo _etatRepo;
    public GetEtatByIdUseCase(IEtatRepo etatRepo)
    {
        _etatRepo = etatRepo;
    }
    public async Task<EtatDto> Execute(int id)
    {
        var etat = await _etatRepo.GetEtatById(id);
        if (etat == null)
        {
            throw new NotFoundException("État non trouvé");
        }
        return new EtatDto
        {
            Id = etat.Id,
            Etat = etat.Etat1
        };
    }
}
