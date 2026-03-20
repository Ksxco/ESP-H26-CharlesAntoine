using ESP.Application.Entities;

namespace ESP.Domain.Interfaces.Repositories;

public interface IFormatRepo
{
    Task<List<Format>> GetAllFormats();
    Task<Format> GetFormatById(int id);
}
