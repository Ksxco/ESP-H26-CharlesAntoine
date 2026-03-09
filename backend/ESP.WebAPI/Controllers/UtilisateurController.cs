using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Exceptions;
using ESP.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UtilisateurController : ControllerBase
{
    private IRegisterUseCase _addUseCase;
    public UtilisateurController(IRegisterUseCase addUseCase)
    {
        _addUseCase = addUseCase;
    }
    [HttpPost("add")]
    public async Task<ActionResult<UtilisateurDto>> Add([FromBody] UtilisateurDto utilisateurDto)
    {
        try
        {
            var createdUser = await _addUseCase.Execute(utilisateurDto);
            return CreatedAtAction(nameof(Add), new { id = createdUser.Id }, createdUser);
        }
        catch (TaskCanceledException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
