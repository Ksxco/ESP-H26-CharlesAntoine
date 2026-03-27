using ESP.Application.DTOS.Domaine;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllDomainesUseCase
{
    Task<List<DomaineDto>> Execute();
}
