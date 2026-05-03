using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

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
    [EnableRateLimiting("loginLimiter")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] AuthDto authDto)
    {
        try
        {
            var token = await _authLoginUseCase.Execute(authDto.Courriel, authDto.MotDePasse);
            return Ok(token);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
