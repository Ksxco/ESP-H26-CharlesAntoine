using ESP.Application.DTOS.Discipline;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllDisciplinesUseCase
{
    Task<List<DisciplineDto>> Execute();
}
