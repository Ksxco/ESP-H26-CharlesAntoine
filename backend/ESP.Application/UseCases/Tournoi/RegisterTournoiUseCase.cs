using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class RegisterTournoiUseCase : IRegisterTournoiUseCase
{
    private readonly ITournoiRepo _tournoiRepo;

    public RegisterTournoiUseCase(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }

    public async Task Execute(int tournoiId, int userId, int equipeId)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            throw new NotFoundException("Tournoi non trouvé");
        }
        if (equipeId != 0)
        {
            await _tournoiRepo.RegisterEquipe(tournoiId, equipeId);
        }
        else
        {
            await _tournoiRepo.RegisterUtilisateur(tournoiId, userId);
        }
    }
}
