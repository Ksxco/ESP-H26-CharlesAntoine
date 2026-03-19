using ESP.Application.DTOS.Tournoi;
using ESP.Application.Entities;
using ESP.Application.UseCases.Tournoi.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class GetAllTournoiUseCase : IGetAllTournoisUseCase
{
    private readonly ITournoiRepo _tournoiRepo;

    public GetAllTournoiUseCase(ITournoiRepo tournoiRepository)
    {
        _tournoiRepo = tournoiRepository;
    }

    public async Task<List<TournoiDto>> Execute()
    {
        var tournois = await _tournoiRepo.GetAll();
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
            DomaineId = t.DomaineId
        }).ToList();
    }
}