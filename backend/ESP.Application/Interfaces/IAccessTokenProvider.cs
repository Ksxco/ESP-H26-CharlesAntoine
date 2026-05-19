
using ESP.Application.Entities;

namespace ESP.Application.Interfaces;

public interface IAccessTokenProvider
{
    string CreateToken(Utilisateur utilisateur);
}
