using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetAllFormatsUseCase : IGetAllFormatsUseCase
{
    private readonly IFormatRepo _formatRepo;
    private readonly ILogger<GetAllFormatsUseCase> _logger;

    public GetAllFormatsUseCase(IFormatRepo formatRepo, ILogger<GetAllFormatsUseCase> logger)
    {
        _formatRepo = formatRepo;
        _logger = logger;
    }

    public async Task<List<FormatDto>> Execute()
    {
        var formats = await _formatRepo.GetAllFormats();
        _logger.LogInformation("Les formats ont été récupérés");
        return formats.Select(f => new FormatDto
        {
            Id = f.Id,
            Format = f.Format1
        }).ToList();
    }
}
