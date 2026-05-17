using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class DeleteTournoiUseCase : IDeleteTournoiUseCase
{
    public readonly ITournoiRepo _tournoiRepo;
    public DeleteTournoiUseCase(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }

    public async Task Execute(int tournoiId)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            throw new NotFoundException("Aucun tournoi trouvé avec l'ID spécifié.");
        }
        await _tournoiRepo.Delete(tournoiId);
    }
}
