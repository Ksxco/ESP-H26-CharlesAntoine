using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Tournoi;

public class TournoiService : ITournoiService
{
    private readonly ITournoiRepo _tournoiRepo;
    public TournoiService(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }
    public Task<List<TournoiDto>> GetAll()
    {
        var tournois = _tournoiRepo.GetAll();
        return tournois.ContinueWith(task =>
        {
            var tournois = task.Result;
            if (tournois == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé");
            }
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
        });
    }
    public Task<List<TournoiDto>> GetByCapitaineId(int capitaineId)
    {
        var tournois = _tournoiRepo.GetByCapitaineId(capitaineId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour ce capitaine");
            }
            return tournoisResult.Select(t => new TournoiDto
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
        });
    }
    public Task<List<TournoiDto>> GetByDomaineId(int domaineId)
    {
        var tournois = _tournoiRepo.GetByDomaineId(domaineId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour ce domaine");
            }
            return tournoisResult.Select(t => new TournoiDto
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
        });
    }
    public Task<List<TournoiDto>> GetByEquipeId(int equipeId)
    {
        var tournois = _tournoiRepo.GetByEquipeId(equipeId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour cette équipe");
            }
            return tournoisResult.Select(t => new TournoiDto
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
        });
    }
    public Task<List<TournoiDto>> GetByUserId(int userId)
    {
        var tournois = _tournoiRepo.GetByUserId(userId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour cet utilisateur");
            }
            return tournoisResult.Select(t => new TournoiDto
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
        });
    }
    public Task<TournoiDto> GetById(int id)
    {
        var tournois = _tournoiRepo.GetById(id);
        return tournois.ContinueWith(task =>
        {
            var tournoi = task.Result;
            if (tournoi == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour cet id");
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
        });
    }
    public Task<CreateUpdateTournoiDto> Create(CreateUpdateTournoiDto createTournoiDto)
    {
        var tournoiToCreate = TournoiMapping.ToEntityCreate(createTournoiDto);
        return _tournoiRepo.Create(tournoiToCreate).ContinueWith(task =>
        {
            var tournoiCreated = task.Result;
            if (tournoiCreated == null)
            {
                throw new ConflictException("Erreur lors de la création du tournoi");
            }
            return TournoiMapping.ToDtoCreate(tournoiCreated);
        });
    }
    public Task<TournoiDto> Update(TournoiDto tournoiDto)
    {
        var tournoiToUpdate = TournoiMapping.ToEntity(tournoiDto);
        return _tournoiRepo.Update(tournoiToUpdate).ContinueWith(task =>
        {
            var tournoiUpdated = task.Result;
            if (tournoiUpdated == null)
            {
                throw new ConflictException("Erreur lors de la mise à jour du tournoi");
            }
            return TournoiMapping.ToDto(tournoiUpdated);
        });
    }
    public Task Delete(int id)
    {
        var tournoiToDelete = _tournoiRepo.GetById(id);
        return tournoiToDelete.ContinueWith(task =>
        {
            var tournoi = task.Result;
            if (tournoi == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour cet id");
            }
            _tournoiRepo.Delete(id);
        });
    }
    public async Task RegisterTournament(int tournoiId, int userId, int equipeId)
    {
        var tournoiToRegister = _tournoiRepo.GetById(tournoiId);
        if (tournoiToRegister == null)
        {
            throw new NotFoundException("Aucun tournoi trouvé pour cet id");
        }
        if (userId == 0)
        {
            throw new ConflictException("L'utilisateur doit être connecté pour s'inscrire à un tournoi");
        }
        if (equipeId == 0)
        {
            await _tournoiRepo.RegisterUtilisateur(tournoiId, userId);
        }
        else
        {
            await _tournoiRepo.RegisterEquipe(tournoiId, equipeId);
        }
    }
    public Task GenerateUpdateBracket(int tournoiId, string typeBracket)
    {
        var tournoiToGenerate = _tournoiRepo.GetById(tournoiId);
        return tournoiToGenerate.ContinueWith(task =>
        {
            var tournoi = task.Result;
            if (tournoi == null)
            {
                throw new NotFoundException("Aucun tournoi trouvé pour cet id");
            }
            if (typeBracket != "simple" && typeBracket != "double")
            {
                throw new ConflictException("Le type de bracket doit être défini.");
            }
            var bracketDto = new BracketDto { Type = typeBracket };
            _tournoiRepo.GenerateUpdateBracket(tournoiId, TournoiMapping.ToBracketEntity(bracketDto));
        });
    }
}
