using ESP.Application.DTOS.Auth;

namespace ESP.Application.UseCase;

public interface IAuthUseCase
{
    public Task<string> Execute(string email, string motDePasse);
}
