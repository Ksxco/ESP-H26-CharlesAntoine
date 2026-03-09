using ESP.Application.Entities;

namespace ESP.Application.DTOS.Auth;

public class AuthDto
{
    public string Courriel { get; set; }
    public string MotDePasse { get; set; }
    
    public AuthDto() { }
}
