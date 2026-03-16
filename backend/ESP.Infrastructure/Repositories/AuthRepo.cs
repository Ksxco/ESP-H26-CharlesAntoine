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
}