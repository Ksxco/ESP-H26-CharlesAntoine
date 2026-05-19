using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class EtatRepo : IEtatRepo
{
    private readonly AppDbContext _context;

    public EtatRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Etat>> GetAllEtats()
    {
        return await _context.Etats.ToListAsync();
    }
    public async Task<Etat> GetEtatById(int id)
    {
        return await _context.Etats.FindAsync(id);
    }
}
