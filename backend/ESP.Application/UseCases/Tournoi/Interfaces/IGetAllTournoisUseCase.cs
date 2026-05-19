using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllTournoisUseCase
{
     Task<List<TournoiDto>> Execute();
}
