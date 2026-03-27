using ESP.Application.DTOS.Tournoi;
using ESP.Application.Entities;

public static class TournoiMapping
{
    // Mapping entre l'entité Tournoi et le DTO TournoiDto
    public static TournoiDto ToDto(this Tournoi entity)
    {
        return new TournoiDto
        {
            Id = entity.Id,
            Nom = entity.Nom,
            DateDebutInscription = entity.DateDebutInscription,
            DateFinInscription = entity.DateFinInscription,
            DateDebutTournoi = entity.DateDebutTournoi,
            DateFinTournoi = entity.DateFinTournoi,
            Description = entity.Description,
            Archive = entity.Archive,
            Cashprize = entity.Cashprize,
            DateCreation = entity.DateCreation,
            DatePublication = entity.DatePublication,
            ResponsableId = entity.ResponsableId,
            EtatId = entity.EtatId,
            FormatId = entity.FormatId,
            DisciplineId = entity.DisciplineId,
            DomaineId = entity.DomaineId
        };
    }
    // Mapping inverse du DTO TournoiDto vers l'entité Tournoi
    public static Tournoi ToEntity(this TournoiDto dto)
    {
        return new Tournoi
        {
            Id = dto.Id,
            Nom = dto.Nom,
            DateDebutInscription = dto.DateDebutInscription,
            DateFinInscription = dto.DateFinInscription,
            DateDebutTournoi = dto.DateDebutTournoi,
            DateFinTournoi = dto.DateFinTournoi,
            Description = dto.Description,
            Archive = dto.Archive,
            Cashprize = dto.Cashprize,
            DateCreation = dto.DateCreation,
            DatePublication = dto.DatePublication,
            ResponsableId = dto.ResponsableId,
            EtatId = dto.EtatId,
            FormatId = dto.FormatId,
            DisciplineId = dto.DisciplineId,
            DomaineId = dto.DomaineId
        };
    }
    // Mapping pour la création d'un tournoi (sans Id)
    public static Tournoi ToEntityCreate(this CreateTournoiDto dto)
    {
        return new Tournoi
        {
            Nom = dto.Nom,
            DateDebutInscription = dto.DateDebutInscription,
            DateFinInscription = dto.DateFinInscription,
            DateDebutTournoi = dto.DateDebutTournoi,
            DateFinTournoi = dto.DateFinTournoi,
            Description = dto.Description,
            Archive = dto.Archive,
            Cashprize = dto.Cashprize,
            DateCreation = dto.DateCreation,
            DatePublication = dto.DatePublication,
            ResponsableId = dto.ResponsableId,
            EtatId = dto.EtatId,
            FormatId = dto.FormatId,
            DisciplineId = dto.DisciplineId,
            DomaineId = dto.DomaineId
        };
    }
    // Mapping inverse du DTO TournoiDto vers l'entité Tournoi pour la création (sans Id)
    public static CreateTournoiDto ToDtoCreate (this Tournoi entity)
    {
        return new CreateTournoiDto
        {
            Nom = entity.Nom,
            DateDebutInscription = entity.DateDebutInscription,
            DateFinInscription = entity.DateFinInscription,
            DateDebutTournoi = entity.DateDebutTournoi,
            DateFinTournoi = entity.DateFinTournoi,
            Description = entity.Description,
            Archive = entity.Archive,
            Cashprize = entity.Cashprize,
            DateCreation = entity.DateCreation,
            DatePublication = entity.DatePublication,
            ResponsableId = entity.ResponsableId,
            EtatId = entity.EtatId,
            FormatId = entity.FormatId,
            DisciplineId = entity.DisciplineId,
            DomaineId = entity.DomaineId
        };
    }
    // Mapping pour la mise à jour d'un tournoi (avec Id)
    public static Tournoi ToEntityUpdate(this TournoiDto dto)
    {
        return new Tournoi
        {
            Id = dto.Id,
            Nom = dto.Nom,
            DateDebutInscription = dto.DateDebutInscription,
            DateFinInscription = dto.DateFinInscription,
            DateDebutTournoi = dto.DateDebutTournoi,
            DateFinTournoi = dto.DateFinTournoi,
            Description = dto.Description,
            Archive = dto.Archive,
            Cashprize = dto.Cashprize,
            DateCreation = dto.DateCreation,
            DatePublication = dto.DatePublication,
            ResponsableId = dto.ResponsableId,
            EtatId = dto.EtatId,
            FormatId = dto.FormatId,
            DisciplineId = dto.DisciplineId,
            DomaineId = dto.DomaineId
        };
    }
    // Mapping inverse du DTO TournoiDto vers l'entité Tournoi pour la mise à jour (avec Id)
    public static TournoiDto ToDtoUpdate(this Tournoi entity)
    {
        return new TournoiDto
        {
            Id = entity.Id,
            Nom = entity.Nom,
            DateDebutInscription = entity.DateDebutInscription,
            DateFinInscription = entity.DateFinInscription,
            DateDebutTournoi = entity.DateDebutTournoi,
            DateFinTournoi = entity.DateFinTournoi,
            Description = entity.Description,
            Archive = entity.Archive,
            Cashprize = entity.Cashprize,
            DateCreation = entity.DateCreation,
            DatePublication = entity.DatePublication,
            ResponsableId = entity.ResponsableId,
            EtatId = entity.EtatId,
            FormatId = entity.FormatId,
            DisciplineId = entity.DisciplineId,
            DomaineId = entity.DomaineId
        };
    }
}
