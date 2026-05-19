using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Etat;

public class EtatService : IEtatService
{
    private readonly IEtatRepo _etatRepo;
    public EtatService(IEtatRepo etatRepo)
    {
        _etatRepo = etatRepo;
    }
    public Task<List<EtatDto>> GetAllEtats()
    {
        var etats = _etatRepo.GetAllEtats();
        return etats.ContinueWith(task =>
        {
            var etatsList = task.Result;
            return etatsList.Select(e => new EtatDto
            {
                Id = e.Id,
                Etat = e.Etat1
            }).ToList();
        });
    }

    public Task<EtatDto> GetEtatById(int id)
    {
        var etat = _etatRepo.GetEtatById(id);
        return etat.ContinueWith(task =>
        {
            var e = task.Result;
            if (e == null)
            {
                throw new NotFoundException($"État avec l'ID {id} non trouvé");
            }
            return new EtatDto
            {
                Id = e.Id,
                Etat = e.Etat1
            };
        });
    }
}
