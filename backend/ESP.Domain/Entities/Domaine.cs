using System;
using System.Collections.Generic;

namespace ESP.Infrastructure;

public partial class Domaine
{
    public int Id { get; set; }

    public string Domaine1 { get; set; } = null!;

    public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();

    public virtual ICollection<Equipe> Equipes { get; set; } = new List<Equipe>();

    public virtual ICollection<Tournoi> Tournois { get; set; } = new List<Tournoi>();
}
