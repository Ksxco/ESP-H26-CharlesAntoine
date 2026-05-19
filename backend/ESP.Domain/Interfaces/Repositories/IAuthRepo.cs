using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IAuthRepo
{
    Task<Utilisateur> FindByEmail(string email);
    Task<string> GetRefreshTokenByEmail(string email);
    Task<Utilisateur> FindByRefreshToken(string refreshToken);
    Task SaveRefreshToken(Utilisateur utilisateur);
}
