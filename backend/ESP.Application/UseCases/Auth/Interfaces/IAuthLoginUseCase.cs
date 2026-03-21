using System.Text.Json.Nodes;

namespace ESP.Application.UseCases.Interfaces;

public interface IAuthLoginUseCase
{
    public Task<JsonObject> Execute(string email, string motDePasse);
}
