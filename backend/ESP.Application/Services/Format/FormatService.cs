using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Format;

public class FormatService : IFormatService
{
    private readonly IFormatRepo _formatRepo;
    public FormatService(IFormatRepo formatRepo)
    {
        _formatRepo = formatRepo;
    }
    public async Task<List<FormatDto>> GetAllFormats()
    {
        var formats = await _formatRepo.GetAllFormats();
        return formats.Select(f => new FormatDto
        {
            Id = f.Id,
            Format = f.Format1
        }).ToList();
    }
    public async Task<FormatDto> GetFormatById(int id)
    {
        var format = await _formatRepo.GetFormatById(id);
        if (format == null)
        {
            throw new NotFoundException("Format non trouvé");
        }
        return new FormatDto
        {
            Id = format.Id,
            Format = format.Format1
        };
    }
}
