using System.Text.Json.Nodes;

namespace ESP.Application.UseCase;

public interface IAuthLoginUseCase
{
    public Task<JsonObject> Execute(string email, string motDePasse);
}
