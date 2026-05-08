using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ESP.Infrastructure.Repositories;

public class AuthRepo : IAuthRepo
{
    private readonly AppDbContext _context;

    public AuthRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Utilisateur> FindByEmail(string email)
    {
        return await _context.Utilisateurs
            .Where(u => u.Courriel == email)
            .FirstOrDefaultAsync();
    }

    public async Task<string> GetRefreshTokenByEmail(string email)
    {
        var user = await _context.Utilisateurs
            .Where(u => u.Courriel == email)
            .Select(u => new { u.RefreshToken })
            .FirstOrDefaultAsync();
        return user.RefreshToken;
    }

    public async Task<Utilisateur> FindByRefreshToken(string refreshToken)
    {
        return await _context.Utilisateurs
            .Where(u => u.RefreshToken == refreshToken)
            .FirstOrDefaultAsync();
    }

    public async Task SaveRefreshToken(Utilisateur utilisateur)
    {
        var existingUser = await _context.Utilisateurs
            .Where(u => u.Id == utilisateur.Id)
            .FirstOrDefaultAsync();
        if (existingUser != null)
        {
            existingUser.RefreshToken = utilisateur.RefreshToken;
            existingUser.RefreshTokenExpiration = utilisateur.RefreshTokenExpiration;

            _context.Utilisateurs.Update(existingUser);
            await _context.SaveChangesAsync();
        }
    }
}