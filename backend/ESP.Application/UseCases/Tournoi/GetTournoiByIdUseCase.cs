using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetTournoiByIdUseCase : IGetTournoiByIdUseCase
{
    private readonly ITournoiRepo _tournoiRepo;

    public GetTournoiByIdUseCase(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }

    public async Task<TournoiDto> Execute(int id)
    {
        var tournoi = await _tournoiRepo.GetById(id);
        if (tournoi == null)
        {
            throw new NotFoundException("Tournoi non trouvé");
        }
        return new TournoiDto
        {
            Id = tournoi.Id,
            Nom = tournoi.Nom,
            DateDebutInscription = tournoi.DateDebutInscription,
            DateFinInscription = tournoi.DateFinInscription,
            DateDebutTournoi = tournoi.DateDebutTournoi,
            DateFinTournoi = tournoi.DateFinTournoi,
            Description = tournoi.Description,
            Archive = tournoi.Archive,
            Cashprize = tournoi.Cashprize,
            DateCreation = tournoi.DateCreation,
            DatePublication = tournoi.DatePublication,
            ResponsableId = tournoi.ResponsableId,
            EtatId = tournoi.EtatId,
            FormatId = tournoi.FormatId,
            DisciplineId = tournoi.DisciplineId,
            DomaineId = tournoi.DomaineId,
            Bracket = tournoi.Bracket,
            IsBracketGenerated = tournoi.IsBracketGenerated
        };
    }
}
