using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IUtilisateurRepo
{
    Task<Utilisateur> FindById(int id);
    Task<Utilisateur> FindByEmail(string email);
    Task<Utilisateur> Add(Utilisateur utilisateur);
}
