using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface ITournoiRepo
{
    Task<Tournoi> GetById(int id);
    Task<List<Tournoi>> GetAll();
    Task<List<Tournoi>> GetByUserId(int userId);
    Task<List<Tournoi>> GetByDomaineId(int disciplineId);
    Task<List<Tournoi>> GetByEquipeId(int equipeId);
    Task<List<Tournoi>> GetByCapitaineId(int capitaineId);
    Task<Tournoi> Create(Tournoi tournoi);
    Task<Tournoi> Update(Tournoi tournoi);
    Task Delete(int id);
    Task RegisterEquipe(int tournoiId, int equipeId);
    Task RegisterUtilisateur(int tournoiId, int userId);
    Task GenerateUpdateBracket(int tournoiId, Bracket bracket);
}