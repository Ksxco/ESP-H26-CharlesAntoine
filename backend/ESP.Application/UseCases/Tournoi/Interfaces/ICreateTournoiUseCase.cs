using ESP.Application.DTOS.Tournoi;

namespace ESP.Application.UseCases.Tournoi.Interfaces;
public interface ICreateTournoiUseCase
{
     Task<TournoiDto> Execute(TournoiDto tournoiDto);
}
