using ESP.Application.DTOS.Discipline;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetDisciplineByIdUseCase
{
    Task<DisciplineDto> Execute(int id);
}
