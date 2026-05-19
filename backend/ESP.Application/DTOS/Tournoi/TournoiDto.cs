using ESP.Application.DTOS;

namespace ESP.Application.DTOS;

public class TournoiDto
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
    public string? Bracket { get; set; }
    public bool IsBracketGenerated { get; set; }
    public virtual DisciplineDto Discipline { get; set; } = null!;
    public virtual DomaineDto Domaine { get; set; } = null!;
    public virtual EtatDto Etat { get; set; } = null!;
    public virtual FormatDto Format { get; set; } = null!;
    public virtual UtilisateurDto Responsable { get; set; } = null!;
    public virtual ICollection<EquipeDto> Equipes { get; set; } = new List<EquipeDto>();

    public TournoiDto() { }
}
