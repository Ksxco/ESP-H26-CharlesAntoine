using ESP.Application.DTOS;
using ESP.Domain.Interfaces.Repositories;
using ESP.Application.UseCases.Interfaces;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetAllDisciplinesUseCase : IGetAllDisciplinesUseCase
{
    private IDisciplineRepo _disciplineRepo;
    private ILogger<GetAllDisciplinesUseCase> _logger;
    public GetAllDisciplinesUseCase(IDisciplineRepo disciplineRepo, ILogger<GetAllDisciplinesUseCase> logger)
    {
        _disciplineRepo = disciplineRepo;
        _logger = logger;
    }

    public async Task<List<DisciplineDto>> Execute()
    {
        var disciplines = await _disciplineRepo.GetAllDisciplines();
        _logger.LogInformation("Les disciplines ont été récupérées");
        return disciplines.Select(d => new DisciplineDto
        {
            Id = d.Id,
            Discipline = d.Discipline1,
            DomaineId = d.DomaineId,
        }).ToList();
    }
}
