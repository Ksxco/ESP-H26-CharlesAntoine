using ESP.Application.DTOS.Etat;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetEtatByIdUseCase
{
    Task<EtatDto> Execute(int id);
}
