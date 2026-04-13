namespace ESP.Application.DTOS.Tournoi;

public class MatchDTO
{
    public int Id { get; set; }
    public int? Equipe1Id { get; set; }
    public int? Equipe2Id { get; set; }
    public string? BestOf { get; set; }
    public int? ScoreEquipe1 { get; set; }
    public int? ScoreEquipe2 { get; set; }
    public string? Gagnant { get; set; }
    public int? ProchainMatchId { get; set; }

}
