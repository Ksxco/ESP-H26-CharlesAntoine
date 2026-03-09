using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IAuthRepo
{
    Task<Utilisateur> FindByEmail(string email);
    Task<Utilisateur> Login(string email, string motDePasse);
}
