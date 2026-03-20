using ESP.Application.DTOS.Format;
using ESP.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FormatController : ControllerBase
{
    private IGetAllFormatsUseCase _getAllFormatsUseCase;
    public FormatController(IGetAllFormatsUseCase getAllFormatsUseCase)
    {
        _getAllFormatsUseCase = getAllFormatsUseCase;
    }

    [HttpPost("getAllFormats")]
    public async Task<ActionResult<FormatDto>> GetAllFormats()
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
