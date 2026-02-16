using System;
using System.Collections.Generic;

namespace ESP.Infrastructure;

public partial class Equipe
{
    public int Id { get; set; }

    public string NomEquipe { get; set; } = null!;

    public string? Description { get; set; }

    public string? Logo { get; set; }

    public int CapitaineId { get; set; }

    public int DomaineId { get; set; }

    public virtual Utilisateur Capitaine { get; set; } = null!;

    public virtual Domaine Domaine { get; set; } = null!;

    public virtual ICollection<Tournoi> Tournois { get; set; } = new List<Tournoi>();

    public virtual ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
}
