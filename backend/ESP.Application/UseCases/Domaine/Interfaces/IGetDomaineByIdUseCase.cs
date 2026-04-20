using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetDomaineByIdUseCase
{
    Task<DomaineDto> Execute(int id);
}
