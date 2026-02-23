using ESP.Application.Entities;
using ESP.Application.DTOS.Auth;

public static class AuthMapper
{
    public static AuthDto ToDto(this Utilisateur entity)
    {
        return new AuthDto
        {
            NomUtilisateur = entity.NomUtilisateur,
            Courriel = entity.Courriel,
            MotDePasse = entity.MotDePasse
        };
    }
    public static Utilisateur ToEntity(this CreateAuthDto dto)
    {
        return new Utilisateur
        {
            NomUtilisateur = dto.NomUtilisateur,
            Courriel = dto.Courriel,
            MotDePasse = dto.MotDePasse
        };
    }
}
