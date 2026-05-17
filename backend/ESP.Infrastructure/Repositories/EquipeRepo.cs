using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ESP.Infrastructure.Repositories;

public class EquipeRepo : IEquipeRepo
{
    private readonly AppDbContext _context;
    public EquipeRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Equipe> GetById(int id)
    {
        return await _context.Equipes.FindAsync(id);
    }
    public async Task<List<Equipe>> GetAll()
    {
        return await _context.Equipes.ToListAsync();
    }
    public async Task<List<Equipe>> GetByUserId(int userId)
    {
        return await _context.Equipes
            .Where(e => e.CapitaineId == userId || e.Utilisateurs.Any(u => u.Id == userId))
            .ToListAsync();
    }
    public async Task<List<Equipe>> GetByCapitainId(int capitaineId)
    {
        return await _context.Equipes
            .Where(e => e.CapitaineId == capitaineId)
            .ToListAsync();
    }
    public async Task<List<Equipe>> GetByTournoiId(int tournoiId)
    {
        return await _context.Equipes
            .Where(e => e.Tournois.Any(t => t.Id == tournoiId))
            .ToListAsync();
    }
    public async Task<Equipe> Create(Equipe equipe, int userId)
    {
        var user = await _context.Utilisateurs.FindAsync(equipe.CapitaineId);
        equipe.CapitaineId = userId;
        equipe.Utilisateurs = new List<Utilisateur> { user };
        _context.Equipes.Add(equipe);
        await _context.SaveChangesAsync();
        return equipe;
    }
    public async Task<Equipe> Update(Equipe equipe)
    {
        var existedEquipe = await _context.Equipes.FirstOrDefaultAsync(e => e.Id == equipe.Id);
        if (existedEquipe != null)
        {
            existedEquipe.NomEquipe = equipe.NomEquipe;
            existedEquipe.Logo = equipe.Logo;
            existedEquipe.Description = equipe.Description;
            existedEquipe.DomaineId = equipe.DomaineId;

            await _context.SaveChangesAsync();
            return existedEquipe;
        }
        return null;
    }
    public async Task Delete(int id)
    {
        var equipe = await _context.Equipes.FindAsync(id);
        if (equipe != null)
        {
            _context.Equipes.Remove(equipe);
            await _context.SaveChangesAsync();
        }
    }
}
