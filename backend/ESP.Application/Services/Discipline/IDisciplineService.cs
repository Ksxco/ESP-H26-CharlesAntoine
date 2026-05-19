using ESP.Application.DTOS;

namespace ESP.Application.Services.Discipline;

public interface IDisciplineService
{
    Task<List<DisciplineDto>> GetAll();
    Task<DisciplineDto> GetById(int id);
}
