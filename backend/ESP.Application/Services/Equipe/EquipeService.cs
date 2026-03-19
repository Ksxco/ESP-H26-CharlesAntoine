using ESP.Application.DTOS.Equipe;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Equipe;

public class EquipeService : IEquipeService
{
    private readonly IEquipeRepo _equipeRepository;
    public EquipeService(IEquipeRepo equipeRepository)
    {
        _equipeRepository = equipeRepository;
    }
    public Task<EquipeDto> GetById(int id)
    {
        var equipes = _equipeRepository.GetById(id);
        return equipes.ContinueWith(task =>
        {
            var equipe = task.Result;
            if (equipe == null)
            {
                throw new Exception("Aucune équipe trouvée avec l'ID spécifié.");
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
        var equipes = _equipeRepository.GetAll();
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new Exception("Aucune équipe trouvée.");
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
        var equipes = _equipeRepository.GetByUserId(userId);
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new Exception("Aucune équipe trouvée pour l'utilisateur spécifié.");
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
        var equipes = _equipeRepository.GetByCapitainId(capitaineId);
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new Exception("Aucune équipe trouvée pour le capitaine spécifié.");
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
        var equipes = _equipeRepository.GetByTournoiId(tournoiId);
        return equipes.ContinueWith(task =>
        {
            var equipeList = task.Result;
            if (equipeList == null)
            {
                throw new Exception("Aucune équipe trouvée pour le tournoi spécifié.");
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
    public Task<EquipeDto> Create(EquipeDto equipeDto)
    {
        var equipeIfExist = _equipeRepository.GetById(equipeDto.Id);
        if (equipeIfExist != null)
        {
            throw new Exception("Une équipe avec cet ID existe déjà.");
        }
        var equipeToCreate = EquipeMapping.ToEntity(equipeDto);
        return _equipeRepository.Create(equipeToCreate).ContinueWith(task =>
        {
            var equipeCreated = task.Result;
            if (equipeCreated == null)
            {
                throw new Exception("La création de l'équipe a échoué.");
            }
            return EquipeMapping.ToDto(equipeCreated);
        });
    }
    public Task<EquipeDto> Update(EquipeDto equipeDto)
    {
        var equipeToUpdate = EquipeMapping.ToEntity(equipeDto);
        return _equipeRepository.Update(equipeToUpdate).ContinueWith(task =>
        {
            var equipeUpdated = task.Result;
            if (equipeUpdated == null)
            {
                throw new Exception("La mise à jour de l'équipe a échoué.");
            }
            return EquipeMapping.ToDto(equipeUpdated);
        });
    }
    public Task Delete(int id)
    {
        var equipeToDelete = _equipeRepository.GetById(id);
        return equipeToDelete.ContinueWith(task =>
        {
            var equipe = task.Result;
            if (equipe == null)
            {
                throw new Exception("Aucune équipe trouvée avec l'ID spécifié.");
            }
            _equipeRepository.Delete(id);
        });
    }
}
