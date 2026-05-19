using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllDomainesUseCase
{
    Task<List<DomaineDto>> Execute();
}
