
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class UpdateBracketUseCase : IUpdateBracketUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    public UpdateBracketUseCase(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }
    public async Task Execute(int tournoiId, string typeBracket)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            throw new InvalidDataException("Le tournoi n'existe pas.");
        }
        if (typeBracket == null)
        {
            throw new InvalidDataException("Le type de bracket est requis.");
        }
        if (typeBracket != "simple" && typeBracket != "double")
        {
            throw new InvalidDataException("Le type de bracket doit être 'simple' ou 'double'.");
        }
        if (!string.IsNullOrWhiteSpace(typeBracket))
        {
            
        }
    }
}
