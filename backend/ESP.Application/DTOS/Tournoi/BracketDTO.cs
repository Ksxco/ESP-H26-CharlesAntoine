using ESP.Application.DTOS;

namespace ESP.Application.DTOS;

public class BracketDto
{
    public string Type { get; set; } = null!;
    public List<RoundDto> Rounds { get; set; } = new List<RoundDto>();

    // La logique de génération du bracket est basée sur un système de tournoi à élimination directe (single elimination),
    // celui-ci a été partiellement réalisé par l'IA. (Ajustements manuels effectués au fur et à mesure)
    // https://chatgpt.com/c/69dd0e0c-60c0-8326-bac1-e671c235c5fc
    public void Generate(List<EquipeDto> equipes)
    {
        var shuffled = equipes.OrderBy(e => Guid.NewGuid()).ToList();

        var rounds = new List<RoundDto>();
        int matchId = 1;

        var currentTeams = shuffled.Select(e => e.Id).ToList();

        while (currentTeams.Count > 1)
        {
            var matches = new List<MatchDto>();

            for (int i = 0; i < currentTeams.Count; i += 2)
            {
                var team1 = currentTeams[i];
                var team2 = (i + 1 < currentTeams.Count) ? currentTeams[i + 1] : 0;

                matches.Add(new MatchDto
                {
                    Id = matchId++,
                    Equipe1Id = team1,
                    Equipe2Id = team2,
                    ScoreEquipe1 = 0,
                    ScoreEquipe2 = 0,
                    GagnantId = 0,
                    ProchainMatchId = 0
                });
            }

            rounds.Add(new RoundDto
            {
                Nom = GetRoundName(currentTeams.Count),
                Matches = matches
            });

            currentTeams = Enumerable.Repeat(0, matches.Count).ToList();
        }

        for (int i = 0; i < rounds.Count - 1; i++)
        {
            var currentRound = rounds[i].Matches;
            var nextRound = rounds[i + 1].Matches;

            for (int j = 0; j < currentRound.Count; j++)
            {
                int nextMatchIndex = j / 2;
                currentRound[j].ProchainMatchId = nextRound[nextMatchIndex].Id;
            }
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

    public void Winner(int matchId, int scoreEquipe1, int scoreEquipe2)
    {
        var match = Rounds.SelectMany(r => r.Matches).First(m => m.Id == matchId);
        if (match != null)
        {
            match.WinnerTeam(scoreEquipe1, scoreEquipe2);
        }
    }

    private string GetRoundName(int teamCount)
    {
        return teamCount switch
        {
            2 => "Finale",
            4 => "Demi-finale",
            8 => "Quart de finale",
            16 => "Huitième de finale",
            32 => "Seizième de finale",
            _ => $"Tour {teamCount}"
        };
    }
}