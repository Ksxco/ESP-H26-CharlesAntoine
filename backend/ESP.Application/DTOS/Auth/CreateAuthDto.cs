namespace ESP.Application.DTOS.Auth;

public class CreateAuthDto
{
    public string NomUtilisateur { get; set; }
    public string Courriel { get; set; }
    public string MotDePasse { get; set; }

    public CreateAuthDto() { }
}
