using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class AuthLogoutUseCase : IAuthLogoutUseCase
{
    private readonly IAuthRepo _authRepo;
    public AuthLogoutUseCase(IAuthRepo authRepo)
    {
        _authRepo = authRepo;
    }

    public async Task Execute(string refreshToken)
    {
        var user = await _authRepo.FindByRefreshToken(refreshToken) ?? throw new NotFoundException("Utilisateur non trouvé");
        user.RefreshToken = null;
        user.RefreshTokenExpiration = null;
        await _authRepo.SaveRefreshToken(user);
    }
}
