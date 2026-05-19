using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class DeleteTournoiUseCase : IDeleteTournoiUseCase
{
    public readonly ITournoiRepo _tournoiRepo;
    private readonly ILogger<DeleteTournoiUseCase> _logger;
    public DeleteTournoiUseCase(ITournoiRepo tournoiRepo, ILogger<DeleteTournoiUseCase> logger)
    {
        _tournoiRepo = tournoiRepo;
        _logger = logger;
    }

    public async Task Execute(int tournoiId)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            _logger.LogError("Aucun tournoi trouvée avec l'ID spécifié.");
            throw new NotFoundException("Aucun tournoi trouvé avec l'ID spécifié.");
        }
        _logger.LogInformation("Le tournoi a été supprimée");
        await _tournoiRepo.Delete(tournoiId);
    }
}
