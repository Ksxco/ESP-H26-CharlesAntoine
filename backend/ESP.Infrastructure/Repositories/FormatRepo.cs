using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using ESP.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class FormatRepo : IFormatRepo
{
    private readonly AppDbContext _context;

    public FormatRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Format>> GetAllFormats()
    {
        return await _context.Formats.ToListAsync();
    }
    public async Task<Format> GetFormatById(int id)
    {
        return await _context.Formats.FindAsync(id);
    }
}
