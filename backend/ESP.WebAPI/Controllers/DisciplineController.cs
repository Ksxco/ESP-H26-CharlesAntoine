using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ESP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplineController : ControllerBase
{
    private IGetAllDisciplinesUseCase _getAllDisciplinesUseCase;
    private IGetDisciplineByIdUseCase _getDisciplineByIdUseCase;
    private ILogger<DisciplineController> _logger;
    public DisciplineController(IGetAllDisciplinesUseCase getAllDisciplinesUseCase, IGetDisciplineByIdUseCase getDisciplineByIdUseCase, ILogger<DisciplineController> logger)
    {
        _getAllDisciplinesUseCase = getAllDisciplinesUseCase;
        _getDisciplineByIdUseCase = getDisciplineByIdUseCase;
        _logger = logger;
    }

    [HttpGet("getAllDisciplines")]
    public async Task<ActionResult> GetAllDisciplines()
    {
        _logger.LogInformation($"{nameof(GetAllDisciplines)}");
        var disciplines = await _getAllDisciplinesUseCase.Execute();
        return Ok(disciplines);
    }

    [HttpGet("getDisciplineById/{id}")]
    public async Task<ActionResult> GetDisciplineById(int id)
    {
        _logger.LogInformation($"{nameof(GetDisciplineById)}");
        var discipline = await _getDisciplineByIdUseCase.Execute(id);
        return Ok(discipline);
    }
}
