using ESP.Application.DTOS.Etat;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EtatController : ControllerBase
{
    private IGetAllEtatsUseCase _getAllEtatsUseCase;
    private IGetEtatByIdUseCase _getEtatByIdUseCase;
    public EtatController(IGetAllEtatsUseCase getAllEtatsUseCase, IGetEtatByIdUseCase getEtatByIdUseCase)
    {
        _getAllEtatsUseCase = getAllEtatsUseCase;
        _getEtatByIdUseCase = getEtatByIdUseCase;
    }

    [HttpGet("getAllEtats")]
    public async Task<ActionResult<EtatDto>> GetAllEtats()
    {
        try
        {
            var etats = await _getAllEtatsUseCase.Execute();
            return Ok(etats);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("getEtatById/{id}")]
    public async Task<ActionResult<EtatDto>> GetEtatById(int id)
    {
        try
        {
            var etat = await _getEtatByIdUseCase.Execute(id);
            return Ok(etat);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
