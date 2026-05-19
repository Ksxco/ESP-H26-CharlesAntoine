using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetAllTournoisUseCase : IGetAllTournoisUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly ILogger<GetAllTournoisUseCase> _logger;

    public GetAllTournoisUseCase(ITournoiRepo tournoiRepository, ILogger<GetAllTournoisUseCase> logger)
    {
        _tournoiRepo = tournoiRepository;
        _logger = logger;
    }

    public async Task<List<TournoiDto>> Execute()
    {
        var tournois = await _tournoiRepo.GetAll();
        _logger.LogInformation("Les tournois ont été récupérés");
        return tournois.Select(t => new TournoiDto
        {
            Id = t.Id,
            Nom = t.Nom,
            DateDebutInscription = t.DateDebutInscription,
            DateFinInscription = t.DateFinInscription,
            DateDebutTournoi = t.DateDebutTournoi,
            DateFinTournoi = t.DateFinTournoi,
            Description = t.Description,
            Archive = t.Archive,
            Cashprize = t.Cashprize,
            DateCreation = t.DateCreation,
            DatePublication = t.DatePublication,
            ResponsableId = t.ResponsableId,
            EtatId = t.EtatId,
            FormatId = t.FormatId,
            DisciplineId = t.DisciplineId,
            DomaineId = t.DomaineId,
            Bracket = t.Bracket,
            IsBracketGenerated = t.IsBracketGenerated
        }).ToList();
    }
}