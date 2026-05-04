using System.Text.Json.Nodes;

namespace ESP.Application.UseCases.Interfaces;

public interface IAuthLoginUseCase
{
    public Task<string> Execute(string email, string motDePasse);
}
