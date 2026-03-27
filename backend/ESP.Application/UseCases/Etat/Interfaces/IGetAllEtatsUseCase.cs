using ESP.Application.DTOS.Etat;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllEtatsUseCase
{
    Task<List<EtatDto>> Execute();
}
