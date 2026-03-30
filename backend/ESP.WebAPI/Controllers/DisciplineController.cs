using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ESP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplineController : ControllerBase
{
    private IGetAllDisciplinesUseCase _getAllDisciplinesUseCase;
    private IGetDisciplineByIdUseCase _getDisciplineByIdUseCase;
    public DisciplineController(IGetAllDisciplinesUseCase getAllDisciplinesUseCase, IGetDisciplineByIdUseCase getDisciplineByIdUseCase)
    {
        _getAllDisciplinesUseCase = getAllDisciplinesUseCase;
        _getDisciplineByIdUseCase = getDisciplineByIdUseCase;
    }

    [HttpGet("getAllDisciplines")]
    public async Task<ActionResult> GetAllDisciplines()
    {
        try
        {
            var disciplines = await _getAllDisciplinesUseCase.Execute();
            return Ok(disciplines);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("getDisciplineById/{id}")]
    public async Task<ActionResult> GetDisciplineById(int id)
    {
        try
        {
            var discipline = await _getDisciplineByIdUseCase.Execute(id);
            return Ok(discipline);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
