using ESP.Application.DTOS;

namespace ESP.Application.DTOS;

public class BracketDto
{
    public string Type { get; set; } = null!;
    public List<RoundDto> Rounds { get; set; } = new List<RoundDto>();

    public void Generate(List<EquipeDto> equipes)
    {
        var shuffledEquipes = equipes.OrderBy(e => Guid.NewGuid()).ToList();
        var numberOfRounds = (int)Math.Ceiling(Math.Log2(shuffledEquipes.Count));
        List<RoundDto> rounds = new List<RoundDto>();
        // Initialiser les rounds
        for (int i = 0; i < numberOfRounds; i++)
        {
            rounds.Add(new RoundDto { Matches = new List<MatchDto>() });
        }
        // Calculer le nombre de matchs pour chaque round
        for (int i = 0; i < numberOfRounds; i++)
        {
            int matchesInRound = (int)Math.Pow(2, numberOfRounds - i - 1);
            for (int j = 0; j < matchesInRound; j++)
            {
                rounds[i].Matches.Add(new MatchDto { Id = j + 1 });
            }
        }
        // Générer les matchs pour le premier tour
        int equipesIndex = 0;
        foreach (var match in rounds[0].Matches)
        {
            if (equipesIndex < shuffledEquipes.Count)
            {
                match.SetTeams(shuffledEquipes[equipesIndex].Id, shuffledEquipes[equipesIndex + 1].Id);
                equipesIndex += 2;
            }
        }
        // Générer les matchs pour les tours suivants
        for (int i = 1; i < numberOfRounds; i++)
        {
            int matchesInRound = (int)Math.Pow(2, numberOfRounds - i - 1);
            for (int j = 0; j < matchesInRound; j++)
            {
                rounds[i].Matches.Add(new MatchDto { ProchainMatchId = rounds[i - 1].Matches[j * 2].Id });
                rounds[i].Matches.Add(new MatchDto { ProchainMatchId = rounds[i - 1].Matches[j * 2 + 1].Id });
            }
        }
        // Lier les matchs entre les rounds
        for (int i = 0; i < numberOfRounds - 1; i++)
        {
            for (int j = 0; j < rounds[i].Matches.Count; j++)
            {
                rounds[i].Matches[j].ProchainMatchId = rounds[i + 1].Matches[j / 2].Id;
            }
        }
        // Nommer les rounds
        string[] roundsName = { "Quarts de finale", "Demi-finales", "Finale" }; // Noms pour les rounds, à adapter selon le nombre de rounds 
        for (int i = 0; i < numberOfRounds - 1; ++i)
        {
            rounds[i].Nom = roundsName[numberOfRounds - 1];
        }
        Rounds = rounds;
    }

    public void Update(int matchId, int scoreEquipe1, int scoreEquipe2)
    {
        var match = Rounds.SelectMany(r => r.Matches).First(m => m.Id == matchId);
        if (match != null)
        {
            match.SetResult(scoreEquipe1, scoreEquipe2);
        }
    }
}