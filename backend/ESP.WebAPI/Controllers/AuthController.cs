using ESP.Application.DTOS;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private IAuthLoginUseCase _authLoginUseCase;
    private IAuthLogoutUseCase _authLogoutUseCase;
    private IAuthRefreshUseCase _authRefreshUseCase;
    public AuthController(
        IAuthLoginUseCase authUseCase,
        IAuthLogoutUseCase logoutUseCase,
        IAuthRefreshUseCase refreshUseCase)
    {
        _authLoginUseCase = authUseCase;
        _authLogoutUseCase = logoutUseCase;
        _authRefreshUseCase = refreshUseCase;
    }

    [HttpPost("login")]
    [EnableRateLimiting("loginLimiter")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] AuthDto authDto)
    {
        try
        {
            var result = await _authLoginUseCase.Execute(authDto.Courriel, authDto.MotDePasse);
            Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(1),
                IsEssential = true
            });
            return Ok(new { accessToken = result.AccessToken });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("refresh")]
    public async Task<ActionResult> Refresh()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest("Le refreshToken est manquant.");
        }

        try
        {
            var result = await _authRefreshUseCase.Execute(refreshToken);
            Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(1),
                IsEssential = true
            });
            return Ok(new { accessToken = result.AccessToken });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest("Le refreshToken est manquant.");
        }

        try
        {
            await _authLogoutUseCase.Execute(refreshToken);
            Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(-1),
                IsEssential = true
            });
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
