using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;
public interface ICreateTournoiUseCase
{
     Task<CreateTournoiDto> Execute(CreateTournoiDto createTournoiDto);
}
