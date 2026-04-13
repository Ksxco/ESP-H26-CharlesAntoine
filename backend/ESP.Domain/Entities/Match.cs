namespace ESP.Application.Entities;

public partial class Match
{
    public int Id { get; set; }
    public int? Equipe1Id { get; set; }
    public int? Equipe2Id { get; set; }
    public string? BestOf { get; set; }
    public int? ScoreEquipe1 { get; set; }
    public int? ScoreEquipe2 { get; set; }
    public string? Gagnant { get; set; }
    public int? ProchainMatchId { get; set; }

    public void UpdateMatch(int matchId, int? equipe1Id, int? equipe2Id, string? bestOf, int? scoreEquipe1, int? scoreEquipe2, string? gagnant, int? prochainMatchId)
    {
        Id = matchId;
        Equipe1Id = equipe1Id;
        Equipe2Id = equipe2Id;
        BestOf = bestOf;
        ScoreEquipe1 = scoreEquipe1;
        ScoreEquipe2 = scoreEquipe2;
        Gagnant = gagnant;
        ProchainMatchId = prochainMatchId;
    }
}
