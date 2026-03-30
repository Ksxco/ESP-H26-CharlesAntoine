using ESP.Application.DTOS.Tournoi;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TournoiController : ControllerBase
{
    private IGetAllTournoisUseCase _getAllTournoisUseCase;
    private ICreateTournoiUseCase _createTournoiUseCase;
    public TournoiController(IGetAllTournoisUseCase getAllTournoisUseCase, ICreateTournoiUseCase createTournoiUseCase)
    {
        _getAllTournoisUseCase = getAllTournoisUseCase;
        _createTournoiUseCase = createTournoiUseCase;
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
}
