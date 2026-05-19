using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllEquipesUseCase
{
    Task<List<EquipeDto>> Execute();
}
