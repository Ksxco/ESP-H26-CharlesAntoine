using ESP.Application.DTOS.Auth;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private IAuthLoginUseCase _authLoginUseCase;
    public AuthController(IAuthLoginUseCase authUseCase)
    {
        _authLoginUseCase = authUseCase;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] AuthDto authDto)
    {
        try
        {
            var user = await _authLoginUseCase.Execute(authDto.Courriel, authDto.MotDePasse);
            return Ok(user);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
