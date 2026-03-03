using ESP.Application.DTOS;
using ESP.Application.DTOS.Auth;

namespace ESP.Application.Service.Auth;

public interface IHashingService
{
    public Task<AuthDto> HashPassword(string motDePasse);
    public Task<bool> VerifyPassword(string motDePasse, string hashMotDePasse);
}