using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases.Equipe.Interfaces;

public interface IEquipeUseCase
{
    Task<EquipeDto> Execute(EquipeDto equipeDto);
}
