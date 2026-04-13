using ESP.Application.Entities;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;

namespace ESP.Application.UseCases;

public class GenerateBracketUseCase : IGenerateBracketUseCase
{
    private readonly ITournoiRepo _tournoiRepo;
    public GenerateBracketUseCase(ITournoiRepo tournoiRepo)
    {
        _tournoiRepo = tournoiRepo;
    }

    public async Task Execute(int tournoiId, string typeBracket)
    {
        var tournoi = await _tournoiRepo.GetById(tournoiId);
        if (tournoi == null)
        {
            throw new InvalidDataException("Le tournoi n'existe pas.");
        }

        var bracket = new Bracket();
        bracket.Type = typeBracket;
        var rngTeam = new Random();
        var matchId = 1;
        int totalRounds = (int)Math.Ceiling(Math.Log2(tournoi.Equipes.Count));
        List<Round> rounds = new();

        if (tournoi.Equipes.Count >= 2)
        {
            for (int r = 1; r <= totalRounds; r++)
            {
                int matchesInRound = (int)Math.Ceiling(tournoi.Equipes.Count / Math.Pow(2, r));
                var round = new Round { Nom = $"Round {r}", Matches = new List<Match>() };
                for (int m = 0; m < matchesInRound; m++)
                {
                    var match = new Match { Id = matchId++ };
                    round.Matches.Add(match);
                }
            }
            foreach (var match in rounds)
            {                 
                var equipesDisponibles = tournoi.Equipes.Where(e => 
                !rounds.SelectMany(r => r.Matches)
                       .SelectMany(m => new[] { m.Equipe1Id, m.Equipe2Id })
                       .Contains(e.Id)).ToList();
                if (equipesDisponibles.Count >= 2)
                {
                    var equipe1 = equipesDisponibles[rngTeam.Next(equipesDisponibles.Count)];
                    equipesDisponibles.Remove(equipe1);
                    var equipe2 = equipesDisponibles[rngTeam.Next(equipesDisponibles.Count)];
                    match.Matches.Add(new Match 
                    { 
                        Id = matchId++, 
                        Equipe1Id = equipe1.Id, 
                        Equipe2Id = equipe2.Id 
                    });
                }
                else if (equipesDisponibles.Count == 1)
                {
                    match.Matches.Add(new Match 
                    { 
                        Id = matchId++, 
                        Equipe1Id = equipesDisponibles[0].Id, 
                        Equipe2Id = null,
                        Gagnant = equipesDisponibles[0].NomEquipe
                    });
                }
            }
            bracket.Rounds = rounds;
            var bracketJson = System.Text.Json.JsonSerializer.Serialize(bracket);
            await _tournoiRepo.GenerateUpdateBracket(tournoiId, bracketJson);
        }
        else
        {
            throw new InvalidDataException("Le tournoi doit avoir au moins 2 participants pour générer un bracket.");
        }
    }
}
