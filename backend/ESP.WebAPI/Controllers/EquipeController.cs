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
    public EquipeController(
        IGetAllEquipesUseCase getAllEquipeUseCase, 
        ICreateEquipeUseCase createEquipeUseCase,
        IUpdateEquipeUseCase updateEquipeUseCase,
        IDeleteEquipeUseCase deleteEquipeUseCase,
        IGetEquipesByUserIdUseCase getEquipesByUserIdUseCase,
        IGetEquipeByIdUseCase getEquipeByIdUseCase,
        IGetEquipesByTournoiIdUseCase getEquipesByTournoiIdUseCase)
    {
        _getAllEquipeUseCase = getAllEquipeUseCase;
        _createEquipeUseCase = createEquipeUseCase;
        _updateEquipeUseCase = updateEquipeUseCase;
        _deleteEquipeUseCase = deleteEquipeUseCase;
        _getEquipesByUserIdUseCase = getEquipesByUserIdUseCase;
        _getEquipeByIdUseCase = getEquipeByIdUseCase;
        _getEquipesByTournoiIdUseCase = getEquipesByTournoiIdUseCase;
    }

    [HttpGet("getAllEquipes")]
    public async Task<ActionResult<List<EquipeDto>>> GetAllEquipes()
    {
        var equipes = await _getAllEquipeUseCase.Execute();
        return Ok(equipes);
    }

    [HttpGet("getEquipeById/{id}")]
    public async Task<ActionResult<EquipeDto>> GetEquipeById(int id)
    {
        var equipe = await _getEquipeByIdUseCase.Execute(id);
        return Ok(equipe);
    }

    [HttpGet("getEquipesByTournoiId/{tournoiId}")]
    public async Task<ActionResult<EquipeDto>> GetEquipesByTournoiId(int tournoiId)
    {
        var equipes = await _getEquipesByTournoiIdUseCase.Execute(tournoiId);
        return Ok(equipes);
    }

    [Authorize]
    [HttpGet("getEquipesByUserId/{userId}")]
    public async Task<ActionResult<EquipeDto>> GetEquipesByUserId(int userId)
    {
        var equipes = await _getEquipesByUserIdUseCase.Execute(userId);
        return Ok(equipes);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult<CreateUpdateEquipeDto>> Create([FromBody] CreateUpdateEquipeDto createEquipeDto, [FromQuery] int userId)
    {
        var equipe = await _createEquipeUseCase.Execute(createEquipeDto, userId);
        return CreatedAtAction(nameof(Create), new { id = equipe.Id }, equipe);
    }

    [Authorize]
    [HttpPut("update")]
    public async Task<ActionResult<CreateUpdateEquipeDto>> Update([FromBody] CreateUpdateEquipeDto updateEquipeDto)
    {
        var updatedEquipe = await _updateEquipeUseCase.Execute(updateEquipeDto);
        return Ok(updatedEquipe);
    }

    [Authorize]
    [HttpDelete("delete")]
    public async Task<ActionResult> Delete([FromQuery] int id)
    {
        await _deleteEquipeUseCase.Execute(id);
        return Ok();
    }
}
