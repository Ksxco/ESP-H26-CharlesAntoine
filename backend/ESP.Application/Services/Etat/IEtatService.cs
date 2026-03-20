using ESP.Application.DTOS.Etat;

namespace ESP.Application.Services.Etat;

public interface IEtatService
{
    Task<List<EtatDto>> GetAllEtats();
    Task<EtatDto> GetEtatById(int id);
}
