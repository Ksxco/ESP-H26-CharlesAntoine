using ESP.Application.DTOS.Format;

namespace ESP.Application.Services.Format;

public interface IFormatService
{
    Task<List<FormatDto>> GetAllFormats();
    Task<FormatDto> GetFormatById(int id);
}
