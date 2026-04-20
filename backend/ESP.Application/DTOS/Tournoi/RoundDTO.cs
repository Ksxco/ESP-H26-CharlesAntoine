namespace ESP.Application.DTOS;

public class RoundDto
{
    public string Nom { get; set; } = null!;
    public List<MatchDto> Matches { get; set; } = new List<MatchDto>();
}
