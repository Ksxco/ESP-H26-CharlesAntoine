using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ESP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DomaineController : ControllerBase
{
    private readonly IGetAllDomainesUseCase _getAllDomainesUseCase;
    private readonly IGetDomaineByIdUseCase _getDomaineByIdUseCase;
    private ILogger<DomaineController> _logger;
    public DomaineController(IGetAllDomainesUseCase getAllDomainesUseCase, IGetDomaineByIdUseCase getDomaineByIdUseCase, ILogger<DomaineController> logger)
    {
        _getAllDomainesUseCase = getAllDomainesUseCase;
        _getDomaineByIdUseCase = getDomaineByIdUseCase;
        _logger = logger;
    }

    [HttpGet("getAllDomaines")]
    public async Task<ActionResult> GetAllDomaines()
    {
        _logger.LogInformation($"{nameof(GetAllDomaines)}");
        var domaines = await _getAllDomainesUseCase.Execute();
        return Ok(domaines);
    }

    [HttpGet("getDomaineById/{id}")]
    public async Task<ActionResult> GetDomaineById(int id)
    {
        _logger.LogInformation($"{nameof(GetDomaineById)}");
        var domaine = await _getDomaineByIdUseCase.Execute(id);
        return Ok(domaine);
    }
}
