using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ESP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DomaineController : ControllerBase
{
    private readonly IGetAllDomainesUseCase _getAllDomainesUseCase;
    private readonly IGetDomaineByIdUseCase _getDomaineByIdUseCase;
    public DomaineController(IGetAllDomainesUseCase getAllDomainesUseCase, IGetDomaineByIdUseCase getDomaineByIdUseCase)
    {
        _getAllDomainesUseCase = getAllDomainesUseCase;
        _getDomaineByIdUseCase = getDomaineByIdUseCase;
    }

    [HttpGet("getAllDomaines")]
    public async Task<ActionResult> GetAllDomaines()
    {
        var domaines = await _getAllDomainesUseCase.Execute();
        return Ok(domaines);
    }

    [HttpGet("getDomaineById/{id}")]
    public async Task<ActionResult> GetDomaineById(int id)
    {
        var domaine = await _getDomaineByIdUseCase.Execute(id);
        return Ok(domaine);
    }
}
