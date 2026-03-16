using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IDomaineRepo
{
    Task<List<Domaine>> GetAllDomaines();
    Task<Domaine> GetByDisciplineId(int disciplineId);
}