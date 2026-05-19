namespace ESP.Application.DTOS;

public partial class MatchDto
{
    public int Id { get; set; }
    public int Equipe1Id { get; set; }
    public int Equipe2Id { get; set; }
    public int ScoreEquipe1 { get; set; }
    public int ScoreEquipe2 { get; set; }
    public int LimiteScore { get; set; }
    public int GagnantId { get; set; }
    public int ProchainMatchId { get; set; }

    public void SetResult(int scoreEquipe1, int scoreEquipe2)
    {
        ScoreEquipe1 = scoreEquipe1;
        ScoreEquipe2 = scoreEquipe2;
    }

    public void WinnerTeam(int scoreEquipe1, int scoreEquipe2)
    {
        if (scoreEquipe1 > scoreEquipe2)
        {
            GagnantId = Equipe1Id;
        }
        else
        {
            GagnantId = Equipe2Id;
        }
    }
}