using System;
using System.Collections.Generic;

namespace ESP.Infrastructure;

public partial class Format
{
    public int Id { get; set; }

    public string Format1 { get; set; } = null!;

    public virtual ICollection<Tournoi> Tournois { get; set; } = new List<Tournoi>();
}
