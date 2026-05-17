using ESP.Application.DTOS;
using ESP.Domain.Interfaces.Repositories;
using ESP.Application.UseCases.Interfaces;
using ESP.Application.Exceptions.Type;

namespace ESP.Application.UseCases;

public class GetDisciplineByIdUseCase :  IGetDisciplineByIdUseCase
{
    private readonly IDisciplineRepo _disciplineRepo;
    public GetDisciplineByIdUseCase(IDisciplineRepo disciplineRepo)
    {
        _disciplineRepo = disciplineRepo;
    }
    public async Task<DisciplineDto> Execute(int id)
    {
        var discipline = await _disciplineRepo.GetDisciplineById(id);
        if (discipline == null)
        {
            throw new NotFoundException("Discipline non trouvée");
        }
        return new DisciplineDto
        {
            Id = discipline.Id,
            Discipline = discipline.Discipline1,
            DomaineId = discipline.DomaineId,
        };
    }
}
