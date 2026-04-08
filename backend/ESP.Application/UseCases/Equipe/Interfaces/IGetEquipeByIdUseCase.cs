using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetEquipeByIdUseCase
{
    public Task<EquipeDto> Execute(int id);
}
