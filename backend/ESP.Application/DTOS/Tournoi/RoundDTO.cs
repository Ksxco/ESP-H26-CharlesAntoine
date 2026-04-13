namespace ESP.Application.DTOS.Tournoi;

public class RoundDTO
{
    public string Nom { get; set; } = null!;
    public List<MatchDTO> Matchs { get; set; } = new List<MatchDTO>();
}
