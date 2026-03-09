using ESP.Application.DTOS.Auth;
using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Exceptions;
using ESP.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private ILoginUseCase _loginUseCase;
    public AuthController(ILoginUseCase loginUseCase)
    {
        _loginUseCase = loginUseCase;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] UtilisateurDto utilisateurDto)
    {
        try
        {
            var authDto = await _loginUseCase.Execute(utilisateurDto.Courriel, utilisateurDto.MotDePasse);
            return Ok(authDto);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
