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
        var existedTournoi = await _context.Tournois.FirstOrDefaultAsync(t => t.Id == tournoi.Id);
        if (existedTournoi != null)
        {
            existedTournoi.Nom = tournoi.Nom;
            existedTournoi.DateDebutInscription = tournoi.DateDebutInscription;
            existedTournoi.DateFinInscription = tournoi.DateFinInscription;
            existedTournoi.DateDebutTournoi = tournoi.DateDebutTournoi;
            existedTournoi.DateFinTournoi = tournoi.DateFinTournoi;
            existedTournoi.Description = tournoi.Description;
            existedTournoi.Cashprize = tournoi.Cashprize;
            existedTournoi.DisciplineId = tournoi.DisciplineId;
            existedTournoi.DomaineId = tournoi.DomaineId;

            await _context.SaveChangesAsync();
            return tournoi;
        }
        return null;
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
    public async Task RegisterEquipe(int tournoiId, int equipeId)
    {
        var tournoi = await _context.Tournois.FindAsync(tournoiId);
        if (tournoi != null)
        {
            var equipe = await _context.Equipes.FindAsync(equipeId);
            if (equipe != null)
            {
                tournoi.Equipes.Add(equipe);
                await _context.SaveChangesAsync();
            }
        }
    }
    public async Task RegisterUtilisateur(int tournoiId, int userId)
    {
        var tournoi = await _context.Tournois.FindAsync(tournoiId);
        if (tournoi != null)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(userId);
            if (utilisateur != null)
            {
                var equipe = new Equipe
                {
                    Tournois = new List<Tournoi> { tournoi },
                    Utilisateurs = new List<Utilisateur> { utilisateur }
                };
                _context.Equipes.Add(equipe);
                await _context.SaveChangesAsync();
            }
        }
    }
    public async Task GenerateUpdateBracket(int tournoiId, Bracket bracket)
    {
        var tournoi = await _context.Tournois.FindAsync(tournoiId);
        if (tournoi != null)
        {
            tournoi.SetBracket(bracket);
            tournoi.IsBracketGenerated = true;
            _context.Tournois.Update(tournoi);
            await _context.SaveChangesAsync();
        }
    }
}