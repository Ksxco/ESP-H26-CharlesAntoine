using ESP.Application.DTOS.Discipline;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.Services.Discipline;

public class DisciplineService : IDisciplineService
{
    private readonly IDisciplineRepo _disciplineRepo;
    public DisciplineService(IDisciplineRepo disciplineRepo)
    {
        _disciplineRepo = disciplineRepo;
    }
    
    public Task<List<DisciplineDto>> GetAll()
    {
        var disciplines = _disciplineRepo.GetAllDisciplines();
        return disciplines.ContinueWith(task =>
        {
            var disciplineList = task.Result;
            return disciplineList.Select(d => new DisciplineDto
            {
                Id = d.Id,
                Discipline = d.Discipline1,
                DomaineId = d.DomaineId
            }).ToList();
        });
    }
    public Task<DisciplineDto> GetById(int id)
    {
        var discipline = _disciplineRepo.GetDisciplineById(id);
        return discipline.ContinueWith(task =>
        {
            var d = task.Result;
            if (d == null)
            {
                throw new Exception($"Discipline with id {id} not found.");
            }
            return new DisciplineDto
            {
                Id = d.Id,
                Discipline = d.Discipline1,
                DomaineId = d.DomaineId
            };
        });
    }
}
