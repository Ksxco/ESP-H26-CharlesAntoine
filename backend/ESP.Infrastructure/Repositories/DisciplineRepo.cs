using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class DisciplineRepo : IDisciplineRepo
{
    private readonly AppDbContext _context;

    public DisciplineRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Discipline>> GetAllDisciplines()
    {
        return await _context.Disciplines.ToListAsync();
    }
    public async Task<Discipline> GetDisciplineById(int id)
    {
        return await _context.Disciplines.FindAsync(id);
    }
}

