using System.Text.Json;

namespace ESP.Application.Entities;

public partial class Tournoi
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public DateTime DateDebutInscription { get; set; }

    public DateTime DateFinInscription { get; set; }

    public DateTime DateDebutTournoi { get; set; }

    public DateTime DateFinTournoi { get; set; }

    public string? Description { get; set; }

    public bool? Archive { get; set; }

    public decimal? Cashprize { get; set; }

    public DateTime? DateCreation { get; set; }

    public DateTime? DatePublication { get; set; }

    public int ResponsableId { get; set; }

    public int EtatId { get; set; }

    public int FormatId { get; set; }

    public int DisciplineId { get; set; }

    public int DomaineId { get; set; }

    public string? BracketJson { get; set; }

    public virtual Discipline Discipline { get; set; } = null!;

    public virtual Domaine Domaine { get; set; } = null!;

    public virtual Etat Etat { get; set; } = null!;

    public virtual Format Format { get; set; } = null!;

    public virtual Utilisateur Responsable { get; set; } = null!;

    public virtual ICollection<Equipe> Equipes { get; set; } = new List<Equipe>();

    public Bracket Bracket
    {
        get => string.IsNullOrEmpty(BracketJson) ? new Bracket() : JsonSerializer.Deserialize<Bracket>(BracketJson) ?? new Bracket();
        private set => BracketJson = JsonSerializer.Serialize(value);
    }
    public void SetBracket(Bracket bracket)
    {
        Bracket = bracket;
    }
}
