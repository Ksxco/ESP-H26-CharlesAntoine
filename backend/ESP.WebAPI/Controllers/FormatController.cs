using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FormatController : ControllerBase
{
    private IGetAllFormatsUseCase _getAllFormatsUseCase;
    private IGetFormatByIdUseCase _getFormatByIdUseCase;
    public FormatController(IGetAllFormatsUseCase getAllFormatsUseCase, IGetFormatByIdUseCase getFormatByIdUseCase)
    {
        _getAllFormatsUseCase = getAllFormatsUseCase;
        _getFormatByIdUseCase = getFormatByIdUseCase;
    }

    [HttpGet("getAllFormats")]
    public async Task<ActionResult<FormatDto>> GetAllFormats()
    {
        var formats = await _getAllFormatsUseCase.Execute();
        return Ok(formats);
    }

    [HttpGet("getFormatById/{id}")]
    public async Task<ActionResult<FormatDto>> GetFormatById(int id)
    {
        var format = await _getFormatByIdUseCase.Execute(id);
        return Ok(format);
    }
}
