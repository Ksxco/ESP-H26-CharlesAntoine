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
        var tournois = await _getAllTournoisUseCase.Execute();
        return Ok(tournois);
    }

    [HttpGet("getTournoiById/{id}")]
    public async Task<ActionResult<TournoiDto>> GetTournoiById(int id)
    {
        var tournoi = await _getTournoiByIdUseCase.Execute(id);
        return Ok(tournoi);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult<CreateUpdateTournoiDto>> Create([FromBody] CreateUpdateTournoiDto createTournoiDto)
    {
        var tournoi = await _createTournoiUseCase.Execute(createTournoiDto);
        return CreatedAtAction(nameof(Create), new { id = tournoi.Id }, tournoi);
    }

    [Authorize]
    [HttpPut("update")]
    public async Task<ActionResult> Update([FromBody] CreateUpdateTournoiDto updateTournoiDto)
    {
        var updatedTournoi = await _updateTournoiUseCase.Execute(updateTournoiDto);
        return Ok(updatedTournoi);
    }

    [Authorize]
    [HttpDelete("delete")]
    public async Task<ActionResult> Delete([FromQuery] int id)
    {
        await _deleteTournoiUseCase.Execute(id);
        return Ok();
    }

    [Authorize]
    [HttpPost("registerTournoi")]
    public async Task<ActionResult> RegisterTournoi([FromQuery] int tournoiId, [FromQuery] int userId, [FromQuery] int equipeId)
    {
        await _registerTournoiUseCase.Execute(tournoiId, userId, equipeId);
        return Ok();
    }

    [Authorize]
    [HttpPost("generateBracket")]
    public async Task<ActionResult> GenerateBracket([FromQuery] int tournoiId, [FromQuery] string typeBracket)
    {
        var bracket = await _generateBracketUseCase.Execute(tournoiId, typeBracket);
        return Ok(bracket);
    }
}