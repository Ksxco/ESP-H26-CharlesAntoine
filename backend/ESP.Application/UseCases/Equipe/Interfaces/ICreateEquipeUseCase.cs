using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases.Equipe.Interfaces;

public interface ICreateEquipeUseCase
{
    Task<EquipeDto> Execute(EquipeDto equipeDto);
}
