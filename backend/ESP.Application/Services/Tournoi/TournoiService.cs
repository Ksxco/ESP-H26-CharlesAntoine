using ESP.Application.DTOS.Tournoi;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Tournoi;

public class  TournoiService : ITournoiService
{
    private readonly ITournoiRepo _tournoiRepository;
    public TournoiService(ITournoiRepo tournoiRepository)
    {
        _tournoiRepository = tournoiRepository;
    }
    public Task<List<TournoiDto>> GetAll()
    {
        var tournois = _tournoiRepository.GetAll();
        return tournois.ContinueWith(task =>
        {
            var tournois = task.Result;
            if (tournois == null)
            {
                throw new Exception("Aucun tournoi trouvé");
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
                DomaineId = t.DomaineId
            }).ToList();
        });
    }
    public Task<List<TournoiDto>> GetByCapitaineId(int capitaineId)
    {
        var tournois = _tournoiRepository.GetByCapitaineId(capitaineId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new Exception("Aucun tournoi trouvé pour ce capitaine");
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
                DomaineId = t.DomaineId
            }).ToList();
        });
    }
    public Task<List<TournoiDto>> GetByDomaineId(int domaineId)
    {
        var tournois = _tournoiRepository.GetByDomaineId(domaineId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new Exception("Aucun tournoi trouvé pour ce domaine");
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
                DomaineId = t.DomaineId
            }).ToList();
        });
    }
    public Task<List<TournoiDto>> GetByEquipeId(int equipeId)
    {
        var tournois = _tournoiRepository.GetByEquipeId(equipeId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new Exception("Aucun tournoi trouvé pour cette équipe");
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
                DomaineId = t.DomaineId
            }).ToList();
        });
    }
    public Task<List<TournoiDto>> GetByUserId(int userId)
    {
        var tournois = _tournoiRepository.GetByUserId(userId);
        return tournois.ContinueWith(task =>
        {
            var tournoisResult = task.Result;
            if (tournoisResult == null)
            {
                throw new Exception("Aucun tournoi trouvé pour cet utilisateur");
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
                DomaineId = t.DomaineId
            }).ToList();
        });
    }
    public Task<TournoiDto> GetById(int id)
    {
        var tournois = _tournoiRepository.GetById(id);
        return tournois.ContinueWith(task =>
        {
            var tournoi = task.Result;
            if (tournoi == null)
            {
                throw new Exception("Aucun tournoi trouvé pour cet id");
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
                DomaineId = tournoi.DomaineId
            };
        });
    }
    public Task<TournoiDto> Create(TournoiDto tournoiDto)
    {
        var tournoiIfExist = _tournoiRepository.GetById(tournoiDto.Id);
        if (tournoiIfExist != null)
        {
            throw new Exception("Un tournoi avec cet id existe déjà");
        }
        var tournoiToCreate = TournoiMapping.ToEntity(tournoiDto);
        return _tournoiRepository.Create(tournoiToCreate).ContinueWith(task =>
        {
            var tournoiCreated = task.Result;
            if (tournoiCreated == null)
            {
                throw new Exception("Erreur lors de la création du tournoi");
            }
            return TournoiMapping.ToDto(tournoiCreated);
        });
    }
    public Task<TournoiDto> Update(TournoiDto tournoiDto)
    {
        var tournoiToUpdate = TournoiMapping.ToEntity(tournoiDto);
        return _tournoiRepository.Update(tournoiToUpdate).ContinueWith(task =>
        {
            var tournoiUpdated = task.Result;
            if (tournoiUpdated == null)
            {
                throw new Exception("Erreur lors de la mise à jour du tournoi");
            }
            return TournoiMapping.ToDto(tournoiUpdated);
        });
    }
    public Task Delete(int id)
    {
        var tournoiToDelete = _tournoiRepository.GetById(id);
        return tournoiToDelete.ContinueWith(task =>
        {
            var tournoi = task.Result;
            if (tournoi == null)
            {
                throw new Exception("Aucun tournoi trouvé pour cet id");
            }
            _tournoiRepository.Delete(id);
        });
    }
}
