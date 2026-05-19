using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GenerateBracketUseCase : IGenerateBracketUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly IEquipeRepo _equipeRepo;
    private readonly ILogger<GenerateBracketUseCase> _logger;
    public GenerateBracketUseCase(ITournoiRepo tournoiRepo, IEquipeRepo equipeRepo, ILogger<GenerateBracketUseCase> logger)
    {
        _tournoiRepo = tournoiRepo;
        _equipeRepo = equipeRepo;
        _logger = logger;
    }

    public async Task<BracketDto> Execute(int tournoiId, string typeBracket)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        var equipes = await _equipeRepo.GetByTournoiId(tournoiId);
        if (tournoi == null)
        {
            _logger.LogError("Le tournoi n'existe pas.");
            throw new NotFoundException("Le tournoi n'existe pas.");
        }
        _logger.LogInformation("Le tournoi a été récupéré");
        if (equipes == null || equipes.Count == 0)
        {
            _logger.LogError("Le tournoi n'a pas de participants.");
            throw new InvalidDataException("Le tournoi n'a pas de participants.");
        }
        _logger.LogInformation("Les équipes ont été récupérées");

        if (equipes.Count >= 2)
        {
            var bracket = new BracketDto { Type = typeBracket };
            bracket.Generate(EquipeMapping.ToEquipeDtos(equipes));
            await _tournoiRepo.GenerateUpdateBracket(tournoiId, TournoiMapping.ToBracketEntity(bracket));
            _logger.LogInformation("Le bracket a été créé");
            return bracket;
        }
        else
        {
            _logger.LogError("Le tournoi doit avoir au moins 2 participants pour générer un bracket.");
            throw new InvalidDataException("Le tournoi doit avoir au moins 2 participants pour générer un bracket.");
        }
    }
}
