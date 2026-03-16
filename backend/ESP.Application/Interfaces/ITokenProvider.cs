
using ESP.Application.Entities;

namespace ESP.Application.Interfaces;

public interface ITokenProvider
{
    string CreateToken(Utilisateur utilisateur);
}
