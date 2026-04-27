using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;
public interface ICreateTournoiUseCase
{
     Task<CreateUpdateTournoiDto> Execute(CreateUpdateTournoiDto createTournoiDto);
}
