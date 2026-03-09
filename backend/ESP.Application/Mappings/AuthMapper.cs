using ESP.Application.Entities;
using ESP.Application.DTOS.Auth;

public static class AuthMapping
{
    // Mapping entre l'entité Utilisateur et le DTO AuthDto
    public static AuthDto ToDto(this Utilisateur entity)
    {
        return new AuthDto
        {
            Courriel = entity.Courriel,
            MotDePasse = entity.MotDePasse
        };
    }
    // Mapping entre le DTO CreateAuthDto et l'entité Utilisateur
    public static Utilisateur ToEntity(this AuthDto dto)
    {
        return new Utilisateur
        {
            Courriel = dto.Courriel,
            MotDePasse = dto.MotDePasse
        };
    }
}
