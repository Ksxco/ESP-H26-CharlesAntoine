using ESP.Application.DTOS.Equipe;

namespace ESP.Application.UseCases;

public interface IGetAllEquipesUseCase
{
    Task<List<EquipeDto>> Execute();
}
