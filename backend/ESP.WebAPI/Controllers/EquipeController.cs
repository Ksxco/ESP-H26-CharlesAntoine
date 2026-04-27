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

    [HttpGet("getEquipesByTournoiId/{tournoiId}")]
    public async Task<ActionResult<EquipeDto>> GetEquipesByTournoiId(int tournoiId)
    {
        try
        {
            var equipes = await _getEquipesByTournoiIdUseCase.Execute(tournoiId);
            return Ok(equipes);
        }
        catch (InvalidDataException ex)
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

    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult<CreateUpdateEquipeDto>> Create([FromBody] CreateUpdateEquipeDto createEquipeDto, [FromQuery] int userId)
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

    [Authorize]
    [HttpPut("update")]
    public async Task<ActionResult<CreateUpdateEquipeDto>> Update([FromBody] CreateUpdateEquipeDto updateEquipeDto)
    {
        try
        {
            await _updateEquipeUseCase.Execute(updateEquipeDto);
            return Ok();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpDelete("delete/{equipeId}")]
    public async Task<ActionResult> Delete(int equipeId)
    {
        try
        {
            await _deleteEquipeUseCase.Execute(equipeId);
            return Ok();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
