using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetEquipesByTournoiIdUseCase
{
    public Task<List<EquipeDto>> Execute(int tournoiId);
}
