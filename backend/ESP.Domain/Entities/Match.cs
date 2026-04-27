namespace ESP.Application.Entities;

public partial class Match
{
    public int Id { get; set; }
    public int Equipe1Id { get; set; }
    public int Equipe2Id { get; set; }
    public int ScoreEquipe1 { get; set; }
    public int ScoreEquipe2 { get; set; }
    public int LimiteScore { get; set; }
    public int GagnantId { get; set; }
    public int ProchainMatchId { get; set; }
}
