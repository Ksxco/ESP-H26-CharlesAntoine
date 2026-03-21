using ESP.Application.DTOS.Format;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GetAllFormatsUseCase : IGetAllFormatsUseCase
{
    private readonly IFormatRepo _formatRepo;

    public GetAllFormatsUseCase(IFormatRepo formatRepo)
    {
        _formatRepo = formatRepo;
    }

    public async Task<List<FormatDto>> Execute()
    {
        var formats = await _formatRepo.GetAllFormats();
        return formats.Select(f => new FormatDto
        {
            Id = f.Id,
            Format = f.Format1
        }).ToList();
    }
}
