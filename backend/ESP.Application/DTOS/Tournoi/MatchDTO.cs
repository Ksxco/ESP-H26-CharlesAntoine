namespace ESP.Application.DTOS;

public partial class MatchDto
{
    public int Id { get; set; }
    public int Equipe1Id { get; set; }
    public int Equipe2Id { get; set; }
    public int ScoreEquipe1 { get; set; }
    public int ScoreEquipe2 { get; set; }
    public int GagnantId { get; set; }
    public int ProchainMatchId { get; set; }

    public void SetTeams(int equipe1Id, int equipe2Id)
    {
        Equipe1Id = equipe1Id;
        Equipe2Id = equipe2Id;
    }

    public void SetResult(int scoreEquipe1, int scoreEquipe2)
    {
        ScoreEquipe1 = scoreEquipe1;
        ScoreEquipe2 = scoreEquipe2;
        GagnantId = scoreEquipe1 > scoreEquipe2 ? Equipe1Id : Equipe2Id;
    }

    public void WinnerTeam(int gagnant)
    {
        if (Equipe1Id == 0)
            Equipe1Id = gagnant;
        else if (Equipe2Id == 0)
            Equipe2Id = gagnant;
    }
}