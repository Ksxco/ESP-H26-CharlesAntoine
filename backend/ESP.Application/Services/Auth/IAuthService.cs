using ESP.Application.DTOS;

namespace ESP.Application.Service.Auth;

public interface IAuthService
{
    public Task<AuthDto> Login(string email, string motDePasse);
}
