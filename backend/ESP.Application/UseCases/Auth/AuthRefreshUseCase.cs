using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.Interfaces;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class AuthRefreshUseCase : IAuthRefreshUseCase
{
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly IRefreshTokenProvider _refreshTokenProvider;
    private readonly IAuthRepo _authRepo;
    private readonly ILogger<AuthRefreshUseCase> _logger;
    public AuthRefreshUseCase(
        IAccessTokenProvider accessTokenProvider,
        IRefreshTokenProvider refreshTokenProvider,
        IAuthRepo authRepo,
        ILogger<AuthRefreshUseCase> logger)
    {
        _accessTokenProvider = accessTokenProvider;
        _refreshTokenProvider = refreshTokenProvider;
        _authRepo = authRepo;
        _logger = logger;
    }
    public async Task<AuthRefresh> Execute(string refreshToken)
    {
        var user = await _authRepo.FindByRefreshToken(refreshToken);
        if (user == null)
        {
            _logger.LogError("L'utilisateur n'existe pas.");
            throw new UnauthorizedException("L'utilisateur n'existe pas.");
        }
        if (user.RefreshToken != refreshToken || user.RefreshTokenExpiration <= DateTime.UtcNow)
        {
            _logger.LogError("Le refresh token est invalide ou expiré.");
            throw new UnauthorizedException("Le refresh token est invalide ou expiré.");
        }
        var newAccessToken = _accessTokenProvider.CreateToken(user);
        var newRefreshToken = _refreshTokenProvider.Generate();
        _logger.LogInformation("Les tokens ont été générés");

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(1);
        await _authRepo.SaveRefreshToken(user);
        _logger.LogInformation($"Le refresh token est enregistré pour l'utilisateur : {user.NomUtilisateur}");

        return new AuthRefresh
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}
