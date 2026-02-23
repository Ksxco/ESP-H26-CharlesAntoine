using ESP.Application.Entities;
using ESP.Application.DTOS.Utilisateur;

public static class UtilisateurMapping
{
    public static UtilisateurDto ToDto(this Utilisateur entity)
    {
        return new UtilisateurDto
        {
            Id = entity.Id,
            NomUtilisateur = entity.NomUtilisateur,
            Nom = entity.Nom,
            Prenom = entity.Prenom,
            Adresse = entity.Adresse,
            Ville = entity.Ville,
            Province = entity.Province,
            Telephone = entity.Telephone,
            Courriel = entity.Courriel
        };
    }
    public static Utilisateur ToEntity(this CreateUtilisateurDto dto)
    {
        return new Utilisateur
        {
            NomUtilisateur = dto.NomUtilisateur,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Adresse = dto.Adresse,
            Ville = dto.Ville,
            Province = dto.Province,
            Telephone = dto.Telephone,
            Courriel = dto.Courriel,
            MotDePasse = dto.MotDePasse
        };
    }
}
