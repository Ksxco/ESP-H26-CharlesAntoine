namespace ESP.Application.Entities;

public partial class Utilisateur
{
    public int Id { get; set; }

    public string NomUtilisateur { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string? Adresse { get; set; }

    public string? Ville { get; set; }

    public string? Province { get; set; }

    public string? Telephone { get; set; }

    public bool EstAdmin { get; set; } = false;
    
    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiration { get; set; }

    public string Courriel { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public virtual ICollection<Equipe> Equipes { get; set; } = new List<Equipe>();

    public virtual ICollection<Tournoi> Tournois { get; set; } = new List<Tournoi>();

    public virtual ICollection<Equipe> EquipesNavigation { get; set; } = new List<Equipe>();
}
