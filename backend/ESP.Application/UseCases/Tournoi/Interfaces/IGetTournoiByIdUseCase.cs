using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetTournoiByIdUseCase
{
    Task<TournoiDto> Execute(int id);
}
