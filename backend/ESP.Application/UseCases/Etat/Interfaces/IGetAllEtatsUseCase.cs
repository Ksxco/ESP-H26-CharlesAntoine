using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllEtatsUseCase
{
    Task<List<EtatDto>> Execute();
}
