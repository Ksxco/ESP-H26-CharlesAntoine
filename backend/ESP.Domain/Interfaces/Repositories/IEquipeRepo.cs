using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IEquipeRepo
{
    Task<Equipe> GetById(int id);
    Task<List<Equipe>> GetAll();
    Task<List<Equipe>> GetByUserId(int userId);
    Task<List<Equipe>> GetByCapitainId(int capitaineId);
    Task<List<Equipe>> GetByTournoiId(int tournoiId);
    Task<Equipe> Create(Equipe equipe, int userId);
    Task<Equipe> Update(Equipe equipe);
    Task Delete(int id);
}
