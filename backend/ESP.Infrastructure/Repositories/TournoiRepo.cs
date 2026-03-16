using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ESP.Infrastructure.Repositories;
public class TournoiRepo : ITournoiRepo
{
    private readonly AppDbContext _context;

    public TournoiRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Tournoi> GetById(int id)
    {
        return await _context.Tournois
            .Where(t => t.Id == id)
            .FirstOrDefaultAsync();
    }
    public async Task<List<Tournoi>> GetAll()
    {
        return await _context.Tournois.ToListAsync();
    }
    public async Task<List<Tournoi>> GetByUserId(int userId)
    {
        return await _context.Tournois
            .Where(t => t.Equipes.Any(e => e.Utilisateurs.Any(u => u.Id == userId)))
            .ToListAsync();
    }
    public async Task<List<Tournoi>> GetByDomaineId(int domaineId)
    {
        return await _context.Tournois
            .Where(t => t.DomaineId == domaineId)
            .ToListAsync();
    }
    public async Task<List<Tournoi>> GetByEquipeId(int equipeId)
    {
        return await _context.Tournois
            .Where(t => t.Equipes.Any(e => e.Id == equipeId))
            .ToListAsync();
    }
    public async Task<List<Tournoi>> GetByCapitaineId(int capitaineId)
    {
        return await _context.Tournois
            .Where(t => t.ResponsableId == capitaineId)
            .ToListAsync();
    }
    public async Task<Tournoi> Create(Tournoi tournoi)
    {
        _context.Tournois.Add(tournoi);
        await _context.SaveChangesAsync();
        return tournoi;
    }
    public async Task<Tournoi> Update(Tournoi tournoi)
    {
        _context.Tournois.Update(tournoi);
        await _context.SaveChangesAsync();
        return tournoi;
    }
    public async Task Delete(int id)
    {
        var tournoi = await _context.Tournois.FindAsync(id);
        if (tournoi != null)
        {
            _context.Tournois.Remove(tournoi);
            await _context.SaveChangesAsync();
        }
    }
}
