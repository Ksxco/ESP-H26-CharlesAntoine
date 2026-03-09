using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            .FirstOrDefaultAsync() ?? throw new Exception($"Utilisateur non trouvé avec l'email {email}");
    }

    public async Task<Utilisateur> Login(string email, string motDePasse)
    {
        var user = await _context.Utilisateurs
            .Where(u => u.Courriel == email)
            .FirstOrDefaultAsync();
        if (user == null || user.MotDePasse != motDePasse)
        {
            throw new Exception("Email ou mot de passe incorrect.");
        }
        return user;
    }
}