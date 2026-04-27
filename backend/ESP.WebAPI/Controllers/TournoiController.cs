using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class TournoiController : ControllerBase
{
    private IGetAllTournoisUseCase _getAllTournoisUseCase;
    private IGetTournoiByIdUseCase _getTournoiByIdUseCase;
    private ICreateTournoiUseCase _createTournoiUseCase;
    private IUpdateTournoiUseCase _updateTournoiUseCase;
    private IDeleteTournoiUseCase _deleteTournoiUseCase;
    private IRegisterTournoiUseCase _registerTournoiUseCase;
    private IGenerateBracketUseCase _generateBracketUseCase;
    public TournoiController(IGetAllTournoisUseCase getAllTournoisUseCase,
        IGetTournoiByIdUseCase getTournoiByIdUseCase,
        ICreateTournoiUseCase createTournoiUseCase,
        IUpdateTournoiUseCase updateTournoiUseCase,
        IDeleteTournoiUseCase deleteTournoiUseCase,
        IRegisterTournoiUseCase registerTournoiUseCase,
        IGenerateBracketUseCase createBracketUseCase
        )
    {
        _getAllTournoisUseCase = getAllTournoisUseCase;
        _getTournoiByIdUseCase = getTournoiByIdUseCase;
        _createTournoiUseCase = createTournoiUseCase;
        _updateTournoiUseCase = updateTournoiUseCase;
        _deleteTournoiUseCase = deleteTournoiUseCase;
        _registerTournoiUseCase = registerTournoiUseCase;
        _generateBracketUseCase = createBracketUseCase;
    }

    [HttpGet("getAllTournois")]
    public async Task<ActionResult<List<TournoiDto>>> GetAllTournois()
    {
        try
        {
            var tournois = await _getAllTournoisUseCase.Execute();
            return Ok(tournois);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("getTournoiById/{id}")]
    public async Task<ActionResult<TournoiDto>> GetTournoiById(int id)
    {
        try
        {
            var tournoi = await _getTournoiByIdUseCase.Execute(id);
            return Ok(tournoi);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult<CreateUpdateTournoiDto>> Create([FromBody] CreateUpdateTournoiDto createTournoiDto)
    {
        try
        {
            var tournoi = await _createTournoiUseCase.Execute(createTournoiDto);
            return CreatedAtAction(nameof(Create), new { id = tournoi.Id }, tournoi);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPut("update")]
    public async Task<ActionResult> Update([FromBody] CreateUpdateTournoiDto updateTournoiDto)
    {
        try
        {
            await _updateTournoiUseCase.Execute(updateTournoiDto);
            return Ok();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpDelete("delete")]
    public async Task<ActionResult> Delete([FromQuery] int id)
    {
        try
        {
            await _deleteTournoiUseCase.Execute(id);
            return Ok();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("registerTournoi")]
    public async Task<ActionResult> RegisterTournoi([FromQuery] int tournoiId, [FromQuery] int userId, [FromQuery] int equipeId)
    {
        try
        {
            await _registerTournoiUseCase.Execute(tournoiId, userId, equipeId);
            return Ok();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("generateBracket")]
    public async Task<ActionResult> GenerateBracket([FromQuery] int tournoiId, [FromQuery] string typeBracket)
    {
        try
        {
            var bracket = await _generateBracketUseCase.Execute(tournoiId, typeBracket);
            return Ok(bracket);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
