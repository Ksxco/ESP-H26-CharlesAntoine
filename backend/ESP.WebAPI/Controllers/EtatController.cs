using ESP.Application.DTOS.Etat;
using ESP.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EtatController : ControllerBase
{
    private IGetAllEtatsUseCase _getAllEtatsUseCase;
    public EtatController(IGetAllEtatsUseCase getAllEtatsUseCase)
    {
        _getAllEtatsUseCase = getAllEtatsUseCase;
    }

    [HttpPost("getAllEtats")]
    public async Task<ActionResult<EtatDto>> GetAllEtats()
    {
        try
        {
            var formats = await _getAllFormatsUseCase.Execute();
            return Ok(formats);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
