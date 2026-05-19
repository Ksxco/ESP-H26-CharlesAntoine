using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UtilisateurController : ControllerBase
{
    private ICreateUtilisateurUseCase _addUseCase;
    private ILogger<UtilisateurController> _logger;
    public UtilisateurController(ICreateUtilisateurUseCase addUseCase, ILogger<UtilisateurController> logger)
    {
        _addUseCase = addUseCase;
        _logger = logger;
    }

    [HttpPost("add")]
    public async Task<ActionResult<CreateUtilisateurDto>> Add([FromBody] CreateUtilisateurDto utilisateurDto)
    {
        _logger.LogInformation($"{nameof(Add)}");
        var createdUser = await _addUseCase.Execute(utilisateurDto);
        return CreatedAtAction(nameof(Add), new { courriel = createdUser.Courriel }, createdUser);
    }
}
