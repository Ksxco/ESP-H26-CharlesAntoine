using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GenerateBracketUseCase : IGenerateBracketUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    public GenerateBracketUseCase(ITournoiRepo tournoiRepo)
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

        if (tournoi.Equipes.Count >= 2)
        {
            var bracket = new BracketDto
            {
                Type = typeBracket,
                Rounds = new List<RoundDto>()
            };
            var equipes = new List<EquipeDto>();
            bracket.Generate(EquipeMapping.ToEquipeDtos(tournoi.Equipes.ToList()), typeBracket);
            await _tournoiRepo.GenerateUpdateBracket(tournoiId, TournoiMapping.ToBracketEntity(bracket));
        }
        else
        {
            throw new InvalidDataException("Le tournoi doit avoir au moins 2 participants pour générer un bracket.");
        }
    }
}
