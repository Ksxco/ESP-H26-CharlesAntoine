using ESP.Application.Entities;
using System.Text.Json.Nodes;

namespace ESP.Application.UseCases.Interfaces;

public interface IAuthLoginUseCase
{
    public Task<AuthRefresh> Execute(string email, string motDePasse);
}
