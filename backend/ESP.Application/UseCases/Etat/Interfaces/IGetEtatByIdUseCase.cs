using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetEtatByIdUseCase
{
    Task<EtatDto> Execute(int id);
}
