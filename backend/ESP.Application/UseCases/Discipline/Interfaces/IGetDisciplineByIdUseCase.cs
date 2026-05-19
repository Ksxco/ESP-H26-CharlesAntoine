using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetDisciplineByIdUseCase
{
    Task<DisciplineDto> Execute(int id);
}
