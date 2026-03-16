using ESP.Application.DTOS.Tournoi;
using ESP.Application.Entities;
using ESP.Application.UseCases.Tournoi.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class TournoiUseCase : ITournoiUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    private readonly IValidator<TournoiDto> _validator;

    public TournoiUseCase(ITournoiRepo tournoiRepository, IValidator<TournoiDto> validator)
    {
        _tournoiRepo = tournoiRepository;
        _validator = validator;
    }

    public async Task<Tournoi> Execute(TournoiDto tournoiDto)
    {
        
    }
}