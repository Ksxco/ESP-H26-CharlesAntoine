using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GenerateBracketUseCase : IGenerateBracketUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly IEquipeRepo _equipeRepo;
    public GenerateBracketUseCase(ITournoiRepo tournoiRepo, IEquipeRepo equipeRepo)
    {
        _tournoiRepo = tournoiRepo;
        _equipeRepo = equipeRepo;
    }

    public async Task<BracketDto> Execute(int tournoiId, string typeBracket)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        var equipes = await _equipeRepo.GetByTournoiId(tournoiId);
        if (tournoi == null)
        {
            throw new NotFoundException("Le tournoi n'existe pas.");
        }
        if (equipes == null || equipes.Count == 0)
        {
            throw new InvalidDataException("Le tournoi n'a pas de participants.");
        }

        if (equipes.Count >= 2)
        {
            var bracket = new BracketDto { Type = typeBracket };
            bracket.Generate(EquipeMapping.ToEquipeDtos(equipes));
            await _tournoiRepo.GenerateUpdateBracket(tournoiId, TournoiMapping.ToBracketEntity(bracket));
            return bracket;
        }
        else
        {
            throw new InvalidDataException("Le tournoi doit avoir au moins 2 participants pour générer un bracket.");
        }
    }
}
