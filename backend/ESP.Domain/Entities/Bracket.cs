namespace ESP.Application.Entities;

public partial class Bracket()
{
    public string Type { get; set; } = null!;
    public List<Round> Rounds { get; set; } = new List<Round>();
}
