using ESP.Application.DTOS;

namespace ESP.Application.Services.Tournoi;

public interface ITournoiService
{
    Task<TournoiDto> GetById(int id);
    Task<List<TournoiDto>> GetAll();
    Task<List<TournoiDto>> GetByUserId(int userId);
    Task<List<TournoiDto>> GetByDomaineId(int domaineId);
    Task<List<TournoiDto>> GetByEquipeId(int equipeId);
    Task<List<TournoiDto>> GetByCapitaineId(int capitaineId);
    Task<CreateUpdateTournoiDto> Create(CreateUpdateTournoiDto createTournoiDto);
    Task<TournoiDto> Update(TournoiDto tournoiDto);
    Task Delete(int id);
    Task RegisterTournament(int tournoiId, int userId, int equipeId);
    Task GenerateUpdateBracket(int tournoiId, string typeBracket);
}
