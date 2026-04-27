using ESP.Application.DTOS;

namespace ESP.Application.Services.Equipe;

public interface IEquipeService
{
    Task<EquipeDto> GetById(int id);
    Task<List<EquipeDto>> GetAll();
    Task<List<EquipeDto>> GetByUserId(int userId);
    Task<List<EquipeDto>> GetByCapitaineId(int capitaineId);
    Task<List<EquipeDto>> GetByTournoiId(int tournoiId);
    Task<CreateUpdateEquipeDto> Create(CreateUpdateEquipeDto createEquipeDto, int userId);
    Task<EquipeDto> Update(EquipeDto equipeDto);
    Task Delete(int id);
}
