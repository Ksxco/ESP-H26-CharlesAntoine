using ESP.Application.DTOS.Utilisateur;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UtilisateurController : ControllerBase
{
    private ICreateUtilisateurUseCase _addUseCase;
    public UtilisateurController(ICreateUtilisateurUseCase addUseCase)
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
