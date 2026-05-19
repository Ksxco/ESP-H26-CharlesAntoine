using ESP.Application.Entities;
using ESP.Application.DTOS;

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
    // Mapping entre l'entité AuthRefresh et le DTO AuthrRefresh
    public static AuthRefreshDto ToDtoRefresh(this AuthRefresh entity)
    {
        return new AuthRefreshDto
        {
            AccessToken = entity.AccessToken,
            RefreshToken = entity.RefreshToken,
        };
    }
    // Mapping entre le DTO AuthRefresh et l'entité AuthRefresh
    public static AuthRefresh ToEntityRefresh(this AuthRefreshDto dto)
    {
        return new AuthRefresh
        {
            AccessToken = dto.AccessToken,
            RefreshToken = dto.RefreshToken,
        };
    }
}
