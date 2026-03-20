using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IEtatRepo
{
    Task<List<Etat>> GetAllEtats();
    Task<Etat> GetEtatById(int id);
}