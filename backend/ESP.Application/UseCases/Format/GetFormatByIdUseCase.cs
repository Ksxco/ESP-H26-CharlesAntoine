using ESP.Application.DTOS;
using ESP.Domain.Interfaces.Repositories;
using ESP.Application.UseCases.Interfaces;
using ESP.Application.Exceptions.Type;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetFormatByIdUseCase : IGetFormatByIdUseCase
{
    private readonly IFormatRepo _formatRepo;
    private readonly ILogger<GetFormatByIdUseCase> _logger;
    public GetFormatByIdUseCase(IFormatRepo formatRepo, ILogger<GetFormatByIdUseCase> logger)
    {
        _formatRepo = formatRepo;
        _logger = logger;
    }
    public async Task<FormatDto> Execute(int id)
    {
        var format = await _formatRepo.GetFormatById(id);
        if (format == null)
        {
            _logger.LogError($"Le format avec l'id {id} n'a pas été trouvé");
            throw new NotFoundException("Format non trouvé");
        }
        _logger.LogInformation($"Le format avec l'id {id} a été obtenu");
        return new FormatDto
        {
            Id = format.Id,
            Format = format.Format1
        };
    }
}
