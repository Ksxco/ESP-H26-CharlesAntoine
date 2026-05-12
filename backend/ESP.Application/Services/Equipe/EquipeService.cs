using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Equipe;

public class EquipeService : IEquipeService
{
    private readonly IEquipeRepo _equipeRepo;
    public EquipeService(IEquipeRepo equipeRepo)
    {
        _equipeRepo = equipeRepo;
    }
    public Task<EquipeDto> GetById(int id)
    {
        var equipes = _equipeRepo.GetById(id);
        return equipes.ContinueWith(task =>
        {
            var equipe = task.Result;
            if (equipe == null)
            {
                throw new NotFoundException("Aucune équipe trouvée avec l'ID spécifié.");
            }
            return new EquipeDto
            {
                Id = equipe.Id,
                NomEquipe = equipe.NomEquipe,
                Description = equipe.Description ?? string.Empty,
                Logo = equipe.Logo ?? string.Empty,
                CapitaineId = equipe.CapitaineId,
                DomaineId = equipe.DomaineId
            };
        });
    }
    public Task<List<EquipeDto>> GetAll()
    {
        var equipes = _equipeRepo.GetAll();
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new NotFoundException("Aucune équipe trouvée.");
            }
            return equipeList.Select(equipe => new EquipeDto
            {
                Id = equipe.Id,
                NomEquipe = equipe.NomEquipe,
                Description = equipe.Description ?? string.Empty,
                Logo = equipe.Logo ?? string.Empty,
                CapitaineId = equipe.CapitaineId,
                DomaineId = equipe.DomaineId
            }).ToList();
        });
    }
    public Task<List<EquipeDto>> GetByUserId(int userId)
    {
        var equipes = _equipeRepo.GetByUserId(userId);
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new NotFoundException("Aucune équipe trouvée pour l'utilisateur spécifié.");
            }
            return equipeList.Select(equipe => new EquipeDto
            {
                Id = equipe.Id,
                NomEquipe = equipe.NomEquipe,
                Description = equipe.Description ?? string.Empty,
                Logo = equipe.Logo ?? string.Empty,
                CapitaineId = equipe.CapitaineId,
                DomaineId = equipe.DomaineId
            }).ToList();
        });
    }
    public Task<List<EquipeDto>> GetByCapitaineId(int capitaineId)
    {
        var equipes = _equipeRepo.GetByCapitainId(capitaineId);
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new NotFoundException("Aucune équipe trouvée pour le capitaine spécifié.");
            }
            return equipeList.Select(equipe => new EquipeDto
            {
                Id = equipe.Id,
                NomEquipe = equipe.NomEquipe,
                Description = equipe.Description ?? string.Empty,
                Logo = equipe.Logo ?? string.Empty,
                CapitaineId = equipe.CapitaineId,
                DomaineId = equipe.DomaineId
            }).ToList();
        });
    }
    public Task<List<EquipeDto>> GetByTournoiId(int tournoiId)
    {
        var equipes = _equipeRepo.GetByTournoiId(tournoiId);
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new NotFoundException("Aucune équipe trouvée pour le tournoi spécifié.");
            }
            return equipeList.Select(equipe => new EquipeDto
            {
                Id = equipe.Id,
                NomEquipe = equipe.NomEquipe,
                Description = equipe.Description ?? string.Empty,
                Logo = equipe.Logo ?? string.Empty,
                CapitaineId = equipe.CapitaineId,
                DomaineId = equipe.DomaineId
            }).ToList();
        });
    }
    public Task<CreateUpdateEquipeDto> Create(CreateUpdateEquipeDto createEquipeDto, int userId)
    {
        var equipeToCreate = EquipeMapping.ToEntityCreate(createEquipeDto);
        return _equipeRepo.Create(equipeToCreate, userId).ContinueWith(task =>
        {
            var equipeCreated = task.Result;
            if (equipeCreated == null)
            {
                throw new ConflictException("La création de l'équipe a échoué.");
            }
            return EquipeMapping.ToDtoCreate(equipeCreated);
        });
    }
    public Task<EquipeDto> Update(EquipeDto equipeDto)
    {
        var equipeToUpdate = EquipeMapping.ToEntity(equipeDto);
        return _equipeRepo.Update(equipeToUpdate).ContinueWith(task =>
        {
            var equipeUpdated = task.Result;
            if (equipeUpdated == null)
            {
                throw new ConflictException("La mise à jour de l'équipe a échoué.");
            }
            return EquipeMapping.ToDto(equipeUpdated);
        });
    }
    public Task Delete(int id)
    {
        var equipeToDelete = _equipeRepo.GetById(id);
        return equipeToDelete.ContinueWith(task =>
        {
            var equipe = task.Result;
            if (equipe == null)
            {
                throw new NotFoundException("Aucune équipe trouvée avec l'ID spécifié.");
            }
            _equipeRepo.Delete(id);
        });
    }
}
