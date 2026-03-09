using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Exceptions;
using ESP.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UtilisateurController : ControllerBase
{
    private IUtilisateurUseCase _addUseCase;
    public UtilisateurController(IUtilisateurUseCase addUseCase)
    {
        _addUseCase = addUseCase;
    }
    [HttpPost("add")]
    public async Task<ActionResult<CreateUtilisateurDto>> Add([FromBody] CreateUtilisateurDto utilisateurDto)
    {
        try
        {
            var createdUser = await _addUseCase.Execute(utilisateurDto);
            return CreatedAtAction(nameof(Add), new { courriel = createdUser.Courriel }, createdUser);
        }
        catch (TaskCanceledException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
