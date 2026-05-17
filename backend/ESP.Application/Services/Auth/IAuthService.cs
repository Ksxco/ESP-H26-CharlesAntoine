using ESP.Application.DTOS;

namespace ESP.Application.Service.Auth;

public interface IAuthService
{
    public Task<AuthDto> Login(string email, string motDePasse);
    public Task<AuthDto> RefreshToken(string refreshToken);
    public Task Logout(string refreshToken);
}
