using System;
using System.Collections.Generic;

namespace ESP.Infrastructure;

public partial class Discipline
{
    public int Id { get; set; }

    public string Discipline1 { get; set; } = null!;

    public int DomaineId { get; set; }

    public virtual Domaine Domaine { get; set; } = null!;

    public virtual ICollection<Tournoi> Tournois { get; set; } = new List<Tournoi>();
}
