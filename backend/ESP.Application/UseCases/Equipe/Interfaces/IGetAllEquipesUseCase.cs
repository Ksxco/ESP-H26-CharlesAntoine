using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllEquipesUseCase
{
    Task<List<EquipeDto>> Execute();
}
