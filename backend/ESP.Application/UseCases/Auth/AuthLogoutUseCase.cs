using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class AuthLogoutUseCase : IAuthLogoutUseCase
{
    private readonly IAuthRepo _authRepo;
    private readonly ILogger<AuthLogoutUseCase> _logger;
    public AuthLogoutUseCase(IAuthRepo authRepo, ILogger<AuthLogoutUseCase> logger)
    {
        _authRepo = authRepo;
        _logger = logger;
    }

    public async Task Execute(string refreshToken)
    {
        var user = await _authRepo.FindByRefreshToken(refreshToken);
        if(user == null)
        {
            _logger.LogError("Utilisateur non trouvé");
            throw new NotFoundException("Utilisateur non trouvé");
        }
        user.RefreshToken = null;
        user.RefreshTokenExpiration = null;
        await _authRepo.SaveRefreshToken(user);
        _logger.LogInformation("Refresh token actualisé");
    }
}
