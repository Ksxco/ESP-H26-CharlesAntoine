using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetEquipesByUserIdUseCase
{
    Task<List<EquipeDto>> Execute(int userId);
}
