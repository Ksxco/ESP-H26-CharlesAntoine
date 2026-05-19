using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetTournoiByIdUseCase : IGetTournoiByIdUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly ILogger<GetTournoiByIdUseCase> _logger;

    public GetTournoiByIdUseCase(ITournoiRepo tournoiRepo, ILogger<GetTournoiByIdUseCase> logger)
    {
        _tournoiRepo = tournoiRepo;
        _logger = logger;
    }

    public async Task<TournoiDto> Execute(int id)
    {
        var tournoi = await _tournoiRepo.GetById(id);
        if (tournoi == null)
        {
            _logger.LogError($"Le tournoi avec l'id {id} n'a pas été trouvé");
            throw new NotFoundException("Tournoi non trouvé");
        }
        _logger.LogInformation($"Le tournoi avec l'id {id} a été obtenu");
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
