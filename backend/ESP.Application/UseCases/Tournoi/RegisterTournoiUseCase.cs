using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class RegisterTournoiUseCase : IRegisterTournoiUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly ILogger<RegisterTournoiUseCase> _logger;

    public RegisterTournoiUseCase(ITournoiRepo tournoiRepo, ILogger<RegisterTournoiUseCase> logger)
    {
        _tournoiRepo = tournoiRepo;
        _logger = logger;
    }

    public async Task Execute(int tournoiId, int userId, int equipeId)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            _logger.LogError("Tournoi non trouvé");
            throw new NotFoundException("Tournoi non trouvé");
        }
        _logger.LogInformation("Le tournoi a été obtenu");
        if (equipeId != 0)
        {
            _logger.LogInformation("L'équipe a été inscrite");
            await _tournoiRepo.RegisterEquipe(tournoiId, equipeId);
        }
        else
        {
            _logger.LogInformation("Lùtilisateur a été inscrit");
            await _tournoiRepo.RegisterUtilisateur(tournoiId, userId);
        }
    }
}
