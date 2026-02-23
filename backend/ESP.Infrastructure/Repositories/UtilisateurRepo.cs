using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

public class UtilisateurRepo : IUtilisateurRepo
{
    private readonly AppDbContext _context;

    public UtilisateurRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Utilisateur> FindById(int id)
    {
        return await _context.Utilisateurs
            .Where(u => u.Id == id)
            .FirstOrDefaultAsync() ?? throw new Exception($"Utilisateur non trouvé avec l'ID {id}");
    }

    public async Task<Utilisateur> FindByEmail(string email)
    {
        return await _context.Utilisateurs
            .Where(u => u.Courriel == email)
            .FirstOrDefaultAsync() ?? throw new Exception($"Utilisateur non trouvé avec l'email {email}");
    }

    public async Task<Utilisateur> Add(Utilisateur utilisateur)
    {
        EntityEntry<Utilisateur> newUser = await _context.Utilisateurs.AddAsync(utilisateur);
        await _context.SaveChangesAsync();
        return newUser.Entity;
    }
}
