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
    private IRegisterTournamentUseCase _registerTournamentUseCase;
    private IGenerateBracketUseCase _generateBracketUseCase;
    public TournoiController(IGetAllTournoisUseCase getAllTournoisUseCase,
        IGetTournoiByIdUseCase getTournoiByIdUseCase,
        ICreateTournoiUseCase createTournoiUseCase,
        IRegisterTournamentUseCase registerTournamentUseCase,
        IGenerateBracketUseCase createBracketUseCase
        )
    {
        _getAllTournoisUseCase = getAllTournoisUseCase;
        _getTournoiByIdUseCase = getTournoiByIdUseCase;
        _createTournoiUseCase = createTournoiUseCase;
        _registerTournamentUseCase = registerTournamentUseCase;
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
    public async Task<ActionResult<CreateTournoiDto>> Create([FromBody] CreateTournoiDto createTournoiDto)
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
    [HttpPost("registerTournament")]
    public async Task<ActionResult> RegisterTournament([FromQuery] int tournoiId, [FromQuery] int userId, [FromQuery] int equipeId)
    {
        try
        {
            await _registerTournamentUseCase.Execute(tournoiId, userId, equipeId);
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
