namespace ESP.Application.DTOS;

public class EquipeDto
{
    public int Id { get; set; }
    public string NomEquipe { get; set; }
    public string Description { get; set; }
    public string Logo { get; set; }
    public int CapitaineId { get; set; }
    public int DomaineId { get; set; }

    public EquipeDto() { }
}
