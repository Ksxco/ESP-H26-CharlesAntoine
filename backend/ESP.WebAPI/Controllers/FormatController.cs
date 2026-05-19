using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FormatController : ControllerBase
{
    private IGetAllFormatsUseCase _getAllFormatsUseCase;
    private IGetFormatByIdUseCase _getFormatByIdUseCase;
    private ILogger<FormatController> _logger;
    public FormatController(IGetAllFormatsUseCase getAllFormatsUseCase, IGetFormatByIdUseCase getFormatByIdUseCase, ILogger<FormatController> logger)
    {
        _getAllFormatsUseCase = getAllFormatsUseCase;
        _getFormatByIdUseCase = getFormatByIdUseCase;
        _logger = logger;
    }

    [HttpGet("getAllFormats")]
    public async Task<ActionResult<FormatDto>> GetAllFormats()
    {
        _logger.LogInformation($"{nameof(GetAllFormats)}");
        var formats = await _getAllFormatsUseCase.Execute();
        return Ok(formats);
    }

    [HttpGet("getFormatById/{id}")]
    public async Task<ActionResult<FormatDto>> GetFormatById(int id)
    {
        _logger.LogInformation($"{nameof(GetFormatById)}");
        var format = await _getFormatByIdUseCase.Execute(id);
        return Ok(format);
    }
}
