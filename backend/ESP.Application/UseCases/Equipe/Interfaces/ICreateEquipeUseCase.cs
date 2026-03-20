using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases;

public interface ICreateEquipeUseCase
{
    Task<EquipeDto> Execute(EquipeDto equipeDto);
}
