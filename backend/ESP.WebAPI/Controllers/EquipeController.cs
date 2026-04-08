using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EquipeController : ControllerBase
{
    private IGetAllEquipesUseCase _getAllEquipeUseCase;
    private ICreateEquipeUseCase _createEquipeUseCase;
    private IGetEquipesByUserIdUseCase _getEquipesByUserIdUseCase;
    private IGetEquipeByIdUseCase _getEquipeByIdUseCase;
    public EquipeController(
        IGetAllEquipesUseCase getAllEquipeUseCase, 
        ICreateEquipeUseCase createEquipeUseCase,
        IGetEquipesByUserIdUseCase getEquipesByUserIdUseCase,
        IGetEquipeByIdUseCase getEquipeByIdUseCase)
    {
        _getAllEquipeUseCase = getAllEquipeUseCase;
        _createEquipeUseCase = createEquipeUseCase;
        _getEquipesByUserIdUseCase = getEquipesByUserIdUseCase;
        _getEquipeByIdUseCase = getEquipeByIdUseCase;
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

    [HttpGet("getEquipeById/{id}")]
    public async Task<ActionResult<EquipeDto>> GetEquipeById(int id)
    {
        try
        {
            var equipe = await _getEquipeByIdUseCase.Execute(id);
            return Ok(equipe);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpGet("getEquipesByUserId/{userId}")]
    public async Task<ActionResult<EquipeDto>> GetEquipesByUserId(int userId)
    {
        try
        {
            var equipes = await _getEquipesByUserIdUseCase.Execute(userId);
            return Ok(equipes);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("create")]
    public async Task<ActionResult<CreateEquipeDto>> Create([FromBody] CreateEquipeDto createEquipeDto, [FromQuery] int userId)
    {
        try
        {
            var equipe = await _createEquipeUseCase.Execute(createEquipeDto, userId);
            return CreatedAtAction(nameof(Create), new { id = equipe.Id }, equipe);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
