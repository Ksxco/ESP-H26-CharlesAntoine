using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetEquipesByUserIdUseCase
{
    Task<List<EquipeDto>> Execute(int userId);
}
