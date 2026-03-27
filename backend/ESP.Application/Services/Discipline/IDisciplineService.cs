using ESP.Application.DTOS.Discipline;

namespace ESP.Application.Services.Discipline;

public interface IDisciplineService
{
    Task<List<DisciplineDto>> GetAll();
    Task<DisciplineDto> GetById(int id);
}
