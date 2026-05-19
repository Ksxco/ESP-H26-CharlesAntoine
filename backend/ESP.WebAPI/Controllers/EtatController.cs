using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EtatController : ControllerBase
{
    private IGetAllEtatsUseCase _getAllEtatsUseCase;
    private IGetEtatByIdUseCase _getEtatByIdUseCase;
    private ILogger<EtatController> _logger;
    public EtatController(IGetAllEtatsUseCase getAllEtatsUseCase, IGetEtatByIdUseCase getEtatByIdUseCase, ILogger<EtatController> logger)
    {
        _getAllEtatsUseCase = getAllEtatsUseCase;
        _getEtatByIdUseCase = getEtatByIdUseCase;
        _logger = logger;
    }

    [HttpGet("getAllEtats")]
    public async Task<ActionResult<EtatDto>> GetAllEtats()
    {
        _logger.LogInformation($"{nameof(GetAllEtats)}");
        var etats = await _getAllEtatsUseCase.Execute();
        return Ok(etats);
    }

    [HttpGet("getEtatById/{id}")]
    public async Task<ActionResult<EtatDto>> GetEtatById(int id)
    {
        _logger.LogInformation($"{nameof(GetEtatById)}");
        var etat = await _getEtatByIdUseCase.Execute(id);
        return Ok(etat);
    }
}
