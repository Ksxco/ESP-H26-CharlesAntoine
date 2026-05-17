using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.Interfaces;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class AuthRefreshUseCase : IAuthRefreshUseCase
{
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly IRefreshTokenProvider _refreshTokenProvider;
    private readonly IAuthRepo _authRepo;
    public AuthRefreshUseCase(
        IAccessTokenProvider accessTokenProvider,
        IRefreshTokenProvider refreshTokenProvider,
        IAuthRepo authRepo)
    {
        _accessTokenProvider = accessTokenProvider;
        _refreshTokenProvider = refreshTokenProvider;
        _authRepo = authRepo;
    }
    public async Task<AuthRefresh> Execute(string refreshToken)
    {
        var user = await _authRepo.FindByRefreshToken(refreshToken);
        if (user == null)
        {
            throw new UnauthorizedException("L'utilisateur n'existe pas.");
        }
        if (user.RefreshToken != refreshToken || user.RefreshTokenExpiration <= DateTime.UtcNow)
        {
            throw new UnauthorizedException("Le refresh token est invalide ou expiré.");
        }
        var newAccessToken = _accessTokenProvider.CreateToken(user);
        var newRefreshToken = _refreshTokenProvider.Generate();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(1);
        await _authRepo.SaveRefreshToken(user);

        return new AuthRefresh
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}
