using ESP.Application.DTOS.Auth;
using System.Text.Json.Nodes;

namespace ESP.Application.UseCase;

public interface IAuthUseCase
{
    public Task<JsonObject> Execute(string email, string motDePasse);
}
