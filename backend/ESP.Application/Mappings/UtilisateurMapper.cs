using ESP.Application.Entities;
using ESP.Application.DTOS.Utilisateur;

public static class UtilisateurMapping
{
    // Mapping entre l'entité Utilisateur et le DTO UtilisateurDto
    public static UtilisateurDto ToDto(this Utilisateur entity)
    {
        return new UtilisateurDto
        {
            Id = entity.Id,
            NomUtilisateur = entity.NomUtilisateur,
            Nom = entity.Nom,
            Prenom = entity.Prenom,
            Adresse = entity.Adresse ?? string.Empty,
            Ville = entity.Ville ?? string.Empty,
            Province = entity.Province ?? string.Empty,
            Telephone = entity.Telephone ?? string.Empty,
            Courriel = entity.Courriel,
            EstAdmin = entity.EstAdmin
        };
    }
    // Mapping inverse du DTO UtilisateurDto vers l'entité Utilisateur
    public static Utilisateur ToEntity(this UtilisateurDto dto)
    {
        return new Utilisateur
        {
            Id = dto.Id,
            NomUtilisateur = dto.NomUtilisateur,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Adresse = dto.Adresse ?? string.Empty,
            Ville = dto.Ville ?? string.Empty,
            Province = dto.Province ?? string.Empty,
            Telephone = dto.Telephone ?? string.Empty,
            Courriel = dto.Courriel,
            EstAdmin = dto.EstAdmin
        };
    }
    // Mapping entre l'entité Utilisateur et le DTO CreateUtilisateurDto
    public static CreateUtilisateurDto ToDtoCreate(this Utilisateur entity)
    {
        return new CreateUtilisateurDto
        {
            NomUtilisateur = entity.NomUtilisateur,
            Nom = entity.Nom,
            Prenom = entity.Prenom,
            Adresse = entity.Adresse ?? string.Empty,
            Ville = entity.Ville ?? string.Empty,
            Province = entity.Province ?? string.Empty,
            Telephone = entity.Telephone ?? string.Empty,
            Courriel = entity.Courriel,
            MotDePasse = entity.MotDePasse,
            EstAdmin = entity.EstAdmin
        };
    }
    // Mapping inverse du DTO CreateUtilisateurDto vers l'entité Utilisateur
    public static Utilisateur ToEntityCreate(this CreateUtilisateurDto dto)
    {
        return new Utilisateur
        {
            NomUtilisateur = dto.NomUtilisateur,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Adresse = dto.Adresse ?? string.Empty,
            Ville = dto.Ville ?? string.Empty,
            Province = dto.Province ?? string.Empty,
            Telephone = dto.Telephone ?? string.Empty,
            Courriel = dto.Courriel,
            MotDePasse = dto.MotDePasse,
            EstAdmin = dto.EstAdmin
        };
    }
}
