using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IUpdateEquipeUseCase
{
    public Task<CreateUpdateEquipeDto> Execute(CreateUpdateEquipeDto updateEquipeDto);
}
