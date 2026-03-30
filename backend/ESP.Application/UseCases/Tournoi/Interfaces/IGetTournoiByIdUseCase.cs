using ESP.Application.DTOS.Tournoi;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetTournoiByIdUseCase
{
    Task<TournoiDto> Execute(int id);
}
