using ESP.Application.DTOS.Auth;

namespace ESP.Application.UseCase;

public interface IAuthUseCase
{
    public Task<AuthDto> Execute(string email, string motDePasse);
}
