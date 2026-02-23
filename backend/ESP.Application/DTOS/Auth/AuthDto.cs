using ESP.Application.Entities;

namespace ESP.Application.DTOS.Auth;

public class AuthDto
{
    public string NomUtilisateur { get; set; }
    public string Courriel { get; set; }
    public string MotDePasse { get; set; }
    
    public AuthDto() { }
}
