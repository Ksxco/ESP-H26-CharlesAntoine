using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface ILoginRepo
{
    Task<Utilisateur?> FindByEmail(string email);
}
