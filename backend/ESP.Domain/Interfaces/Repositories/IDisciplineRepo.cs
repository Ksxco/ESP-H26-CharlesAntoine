using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IDisciplineRepo
{
    Task<List<Discipline>> GetAllDisciplines();
}