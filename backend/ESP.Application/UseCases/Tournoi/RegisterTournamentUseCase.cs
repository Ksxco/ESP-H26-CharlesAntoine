using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class RegisterTournamentUseCase : IRegisterTournamentUseCase
{
    private readonly ITournoiRepo _tournoiRepo;

    public RegisterTournamentUseCase(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }

    public async Task Execute(int tournoiId, int userId, int? equipeId)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            throw new Exception("Tournoi non trouvé");
        }
        if (equipeId != null)
        {
            await _tournoiRepo.RegisterEquipe(tournoiId, equipeId.Value);
        }
        else
        {
            await _tournoiRepo.RegisterUser(tournoiId, userId);
        }
    }
}
