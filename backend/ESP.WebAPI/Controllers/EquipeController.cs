using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EquipeController : ControllerBase
{
    private IGetAllEquipesUseCase _getAllEquipeUseCase;
    private ICreateEquipeUseCase _createEquipeUseCase;
    private IUpdateEquipeUseCase _updateEquipeUseCase;
    private IDeleteEquipeUseCase _deleteEquipeUseCase;
    private IGetEquipesByUserIdUseCase _getEquipesByUserIdUseCase;
    private IGetEquipeByIdUseCase _getEquipeByIdUseCase;
    private IGetEquipesByTournoiIdUseCase _getEquipesByTournoiIdUseCase;
    private ILogger<EquipeController> _logger;
    public EquipeController(
        IGetAllEquipesUseCase getAllEquipeUseCase, 
        ICreateEquipeUseCase createEquipeUseCase,
        IUpdateEquipeUseCase updateEquipeUseCase,
        IDeleteEquipeUseCase deleteEquipeUseCase,
        IGetEquipesByUserIdUseCase getEquipesByUserIdUseCase,
        IGetEquipeByIdUseCase getEquipeByIdUseCase,
        IGetEquipesByTournoiIdUseCase getEquipesByTournoiIdUseCase,
        ILogger<EquipeController> logger)
    {
        _getAllEquipeUseCase = getAllEquipeUseCase;
        _createEquipeUseCase = createEquipeUseCase;
        _updateEquipeUseCase = updateEquipeUseCase;
        _deleteEquipeUseCase = deleteEquipeUseCase;
        _getEquipesByUserIdUseCase = getEquipesByUserIdUseCase;
        _getEquipeByIdUseCase = getEquipeByIdUseCase;
        _getEquipesByTournoiIdUseCase = getEquipesByTournoiIdUseCase;
        _logger = logger;
    }

    [HttpGet("getAllEquipes")]
    public async Task<ActionResult<List<EquipeDto>>> GetAllEquipes()
    {
        _logger.LogInformation($"{nameof(GetAllEquipes)}");
        var equipes = await _getAllEquipeUseCase.Execute();
        return Ok(equipes);
    }

    [HttpGet("getEquipeById/{id}")]
    public async Task<ActionResult<EquipeDto>> GetEquipeById(int id)
    {
        _logger.LogInformation($"{nameof(GetEquipeById)}");
        var equipe = await _getEquipeByIdUseCase.Execute(id);
        return Ok(equipe);
    }

    [HttpGet("getEquipesByTournoiId/{tournoiId}")]
    public async Task<ActionResult<EquipeDto>> GetEquipesByTournoiId(int tournoiId)
    {
        _logger.LogInformation($"{nameof(GetEquipesByTournoiId)}");
        var equipes = await _getEquipesByTournoiIdUseCase.Execute(tournoiId);
        return Ok(equipes);
    }

    [Authorize]
    [HttpGet("getEquipesByUserId/{userId}")]
    public async Task<ActionResult<EquipeDto>> GetEquipesByUserId(int userId)
    {
        _logger.LogInformation($"{nameof(GetEquipesByUserId)}");
        var equipes = await _getEquipesByUserIdUseCase.Execute(userId);
        return Ok(equipes);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult<CreateUpdateEquipeDto>> Create([FromBody] CreateUpdateEquipeDto createEquipeDto, [FromQuery] int userId)
    {
        _logger.LogInformation($"{nameof(Create)}");
        var equipe = await _createEquipeUseCase.Execute(createEquipeDto, userId);
        return CreatedAtAction(nameof(Create), new { id = equipe.Id }, equipe);
    }

    [Authorize]
    [HttpPut("update")]
    public async Task<ActionResult<CreateUpdateEquipeDto>> Update([FromBody] CreateUpdateEquipeDto updateEquipeDto)
    {
        _logger.LogInformation($"{nameof(Update)}");
        var updatedEquipe = await _updateEquipeUseCase.Execute(updateEquipeDto);
        return Ok(updatedEquipe);
    }

    [Authorize]
    [HttpDelete("delete")]
    public async Task<ActionResult> Delete([FromQuery] int id)
    {
        _logger.LogInformation($"{nameof(Delete)}");
        await _deleteEquipeUseCase.Execute(id);
        return Ok();
    }
}
