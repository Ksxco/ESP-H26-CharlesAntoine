using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases.Interfaces;

public interface ICreateEquipeUseCase
{
    Task<CreateEquipeDto> Execute(CreateEquipeDto createEquipeDto, int userId);
}
