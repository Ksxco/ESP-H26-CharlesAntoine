using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface ICreateEquipeUseCase
{
    Task<CreateUpdateEquipeDto> Execute(CreateUpdateEquipeDto createEquipeDto, int userId);
}
