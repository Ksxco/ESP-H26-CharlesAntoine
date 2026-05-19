using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllDisciplinesUseCase
{
    Task<List<DisciplineDto>> Execute();
}
