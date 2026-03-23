using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EquipeController : ControllerBase
{
    private IGetAllEquipesUseCase _getAllEquipeUseCase;
    private ICreateEquipeUseCase _createEquipeUseCase;
    public EquipeController(IGetAllEquipesUseCase getAllEquipeUseCase, ICreateEquipeUseCase createEquipeUseCase)
    {
        _getAllEquipeUseCase = getAllEquipeUseCase;
        _createEquipeUseCase = createEquipeUseCase;
    }

    [HttpGet("getAllEquipes")]
    public async Task<ActionResult<List<EquipeDto>>> GetAllEquipes()
    {
        try
        {
            var equipes = await _getAllEquipeUseCase.Execute();
            return Ok(equipes);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("create")]
    public async Task<ActionResult<CreateEquipeDto>> Create([FromBody] CreateEquipeDto createEquipeDto)
    {
        try
        {
            var equipe = await _createEquipeUseCase.Execute(createEquipeDto);
            return CreatedAtAction(nameof(Create), new { id = equipe.Id }, equipe);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
