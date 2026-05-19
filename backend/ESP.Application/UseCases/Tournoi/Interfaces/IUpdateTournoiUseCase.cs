using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IUpdateTournoiUseCase
{
    public Task<CreateUpdateTournoiDto> Execute(CreateUpdateTournoiDto updateTournoiDto);
}
