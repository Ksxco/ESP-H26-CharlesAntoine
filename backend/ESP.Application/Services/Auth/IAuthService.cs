using ESP.Application.DTOS;
using ESP.Application.DTOS.Auth;

namespace ESP.Application.Service.Auth;

public interface IAuthService
{
    public Task<AuthDto> Login(string email, string motDePasse);

}
