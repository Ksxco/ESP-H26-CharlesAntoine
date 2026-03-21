using ESP.Application.DTOS.Domaine;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetDomaineByIdUseCase
{
    Task<DomaineDto> Execute(int id);
}
