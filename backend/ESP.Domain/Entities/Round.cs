namespace ESP.Application.Entities;

public partial class Round
{
    public string Nom { get; set; } = null!;
    public List<Match> Matches { get; set; } = new List<Match>();
}
