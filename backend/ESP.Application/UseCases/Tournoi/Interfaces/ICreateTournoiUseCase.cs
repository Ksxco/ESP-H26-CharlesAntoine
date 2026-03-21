using ESP.Application.DTOS.Tournoi;

namespace ESP.Application.UseCases.Interfaces;
public interface ICreateTournoiUseCase
{
     Task<TournoiDto> Execute(TournoiDto tournoiDto);
}
