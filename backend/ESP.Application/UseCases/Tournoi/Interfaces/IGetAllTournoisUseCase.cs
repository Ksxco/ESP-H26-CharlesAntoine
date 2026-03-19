using ESP.Application.DTOS.Tournoi;

namespace ESP.Application.UseCases.Tournoi.Interfaces;
public interface IGetAllTournoisUseCase
{
     Task<List<TournoiDto>> Execute();
}
