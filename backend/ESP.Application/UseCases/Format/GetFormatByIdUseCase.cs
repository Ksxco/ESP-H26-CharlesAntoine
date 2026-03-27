using ESP.Application.DTOS.Format;
using ESP.Domain.Interfaces.Repositories;
using ESP.Application.UseCases.Interfaces;

namespace ESP.Application.UseCases;

public class GetFormatByIdUseCase : IGetFormatByIdUseCase
{
    private readonly IFormatRepo _formatRepo;
    public GetFormatByIdUseCase(IFormatRepo formatRepo)
    {
        _formatRepo = formatRepo;
    }
    public async Task<FormatDto> Execute(int id)
    {
        var format = await _formatRepo.GetFormatById(id);
        if (format == null)
        {
            throw new InvalidDataException("Format non trouvé");
        }
        return new FormatDto
        {
            Id = format.Id,
            Format = format.Format1
        };
    }
}
