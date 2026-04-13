namespace ESP.Application.DTOS.Tournoi;

public class BracketDTO
{
    public string Type { get; set; } = null!;
    public List<RoundDTO> Rounds { get; set; } = new List<RoundDTO>();
}
