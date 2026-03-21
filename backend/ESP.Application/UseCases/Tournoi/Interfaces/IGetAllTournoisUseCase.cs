using ESP.Application.DTOS.Tournoi;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllTournoisUseCase
{
     Task<List<TournoiDto>> Execute();
}
