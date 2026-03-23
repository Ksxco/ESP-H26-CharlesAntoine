namespace ESP.Application.DTOS.Equipe;

public class CreateEquipeDto
{
    public int Id { get; set; }
    public string NomEquipe { get; set; }
    public string Description { get; set; }
    public string Logo { get; set; }
    public int CapitaineId { get; set; }
    public int DomaineId { get; set; }

    public CreateEquipeDto() { }
}
