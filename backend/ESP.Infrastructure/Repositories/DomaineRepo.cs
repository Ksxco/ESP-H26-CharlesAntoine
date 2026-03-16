using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class DomaineRepo : IDomaineRepo
{
    private readonly AppDbContext _context;

    public DomaineRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Domaine>> GetAllDomaines()
    {
        return await _context.Domaines.ToListAsync();
    }

    public async Task<Domaine> GetByDisciplineId(int disciplineId)
    {
        return await _context.Domaines
            .Where(d => d.Disciplines.Any(dis => dis.Id == disciplineId))
            .FirstOrDefaultAsync();
    }
}
