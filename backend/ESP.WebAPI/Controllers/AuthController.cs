using ESP.Application.DTOS.Auth;
using ESP.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private IAuthUseCase _authUseCase;
    public AuthController(IAuthUseCase authUseCase)
    {
        _authUseCase = authUseCase;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] AuthDto authDto)
    {
        try
        {
            var user = await _authUseCase.Execute(authDto.Courriel, authDto.MotDePasse);
            return Ok(user);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
