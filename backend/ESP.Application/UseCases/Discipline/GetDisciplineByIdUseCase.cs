using ESP.Application.DTOS;
using ESP.Domain.Interfaces.Repositories;
using ESP.Application.UseCases.Interfaces;
using ESP.Application.Exceptions.Type;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class GetDisciplineByIdUseCase :  IGetDisciplineByIdUseCase
{
    private readonly IDisciplineRepo _disciplineRepo;
    private readonly ILogger<GetDisciplineByIdUseCase> _logger;
    public GetDisciplineByIdUseCase(IDisciplineRepo disciplineRepo, ILogger<GetDisciplineByIdUseCase> logger)
    {
        _disciplineRepo = disciplineRepo;
        _logger = logger;
    }
    public async Task<DisciplineDto> Execute(int id)
    {
        var discipline = await _disciplineRepo.GetDisciplineById(id);
        if (discipline == null)
        {
            _logger.LogError($"La discipline avec l'id {id} n'a pas été trouvée");
            throw new NotFoundException("Discipline non trouvée");
        }
        _logger.LogInformation($"Discipline avec l'id {id} a été obtenue");
        return new DisciplineDto
        {
            Id = discipline.Id,
            Discipline = discipline.Discipline1,
            DomaineId = discipline.DomaineId,
        };
    }
}
