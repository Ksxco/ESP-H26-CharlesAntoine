using ESP.Application.DTOS.Discipline;
using ESP.Domain.Interfaces.Repositories;
using ESP.Application.UseCases.Interfaces;

namespace ESP.Application.UseCases;

public class GetAllDisciplinesUseCase : IGetAllDisciplinesUseCase
{
    private IDisciplineRepo _disciplineRepo;
    public GetAllDisciplinesUseCase(IDisciplineRepo disciplineRepo)
    {
        _disciplineRepo = disciplineRepo;
    }

    public async Task<List<DisciplineDto>> Execute()
    {
        var disciplines = await _disciplineRepo.GetAllDisciplines();
        return disciplines.Select(d => new DTOS.Discipline.DisciplineDto
        {
            Id = d.Id,
            Discipline = d.Discipline1,
            DomaineId = d.DomaineId,
        }).ToList();
    }
}
