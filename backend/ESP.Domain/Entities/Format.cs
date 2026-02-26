namespace ESP.Application.Entities;

public partial class Format
{
    public int Id { get; set; }

    public string Format1 { get; set; } = null!;

    public virtual ICollection<Tournoi> Tournois { get; set; } = new List<Tournoi>();
}
