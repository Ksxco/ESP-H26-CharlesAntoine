using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESP.Application.Entities;

public partial class Round
{
    public string Nom { get; set; }
    public List<Match> Matches { get; set; } = new List<Match>();
}
