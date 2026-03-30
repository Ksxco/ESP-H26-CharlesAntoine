using ESP.Application.DTOS.Equipe;

namespace ESP.Application.Services.Equipe;

public interface IEquipeService
{
    Task<EquipeDto> GetById(int id);
    Task<List<EquipeDto>> GetAll();
    Task<List<EquipeDto>> GetByUserId(int userId);
    Task<List<EquipeDto>> GetByCapitaineId(int capitaineId);
    Task<List<EquipeDto>> GetByTournoiId(int tournoiId);
    Task<CreateEquipeDto> Create(CreateEquipeDto createEquipeDto, int userId);
    Task<EquipeDto> Update(EquipeDto equipeDto);
    Task Delete(int id);
}
