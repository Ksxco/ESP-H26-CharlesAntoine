using ESP.Application.DTOS;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private IAuthLoginUseCase _authLoginUseCase;
    private IAuthLogoutUseCase _authLogoutUseCase;
    private IAuthRefreshUseCase _authRefreshUseCase;
    private ILogger<AuthController> _logger;
    public AuthController(
        IAuthLoginUseCase authUseCase,
        IAuthLogoutUseCase logoutUseCase,
        IAuthRefreshUseCase refreshUseCase,
        ILogger<AuthController> logger)
    {
        _authLoginUseCase = authUseCase;
        _authLogoutUseCase = logoutUseCase;
        _authRefreshUseCase = refreshUseCase;
        _logger = logger;
    }

    [HttpPost("login")]
    [EnableRateLimiting("loginLimiter")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] AuthDto authDto)
    {
        _logger.LogInformation($"{nameof(Login)}");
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

    [HttpPost("refresh")]
    public async Task<ActionResult> Refresh()
    {
        _logger.LogInformation($"{nameof(Refresh)}");
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            _logger.LogWarning("Le refresh token est manquant.");
            throw new NotFoundException("Le refresh token est manquant.");
        }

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

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        _logger.LogInformation($"{nameof(Logout)}");
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            _logger.LogError("Le refresh token est manquant.");
            throw new NotFoundException("Le refresh token est manquant.");
        }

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
}
