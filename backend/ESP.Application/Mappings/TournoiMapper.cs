using ESP.Application.DTOS;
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
            DomaineId = entity.DomaineId,
            Bracket = entity.Bracket,
            IsBracketGenerated = entity.IsBracketGenerated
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
            DomaineId = dto.DomaineId,
            Bracket = dto.Bracket,
            IsBracketGenerated = dto.IsBracketGenerated
        };
    }
    // Mapping pour la création d'un tournoi (sans Id)
    public static Tournoi ToEntityCreate(this CreateUpdateTournoiDto dto)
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
    // Mapping inverse du DTO TournoiDto vers l'entité Tournoi pour la création (sans Id)
    public static CreateUpdateTournoiDto ToDtoCreate(this Tournoi entity)
    {
        return new CreateUpdateTournoiDto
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
    // Mapping pour la mise à jour d'un tournoi (avec Id)
    public static Tournoi ToEntityUpdate(this CreateUpdateTournoiDto dto)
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
    // Mapping inverse du DTO CreateUpdateTournoiDto vers l'entité Tournoi pour la mise à jour (avec Id)
    public static CreateUpdateTournoiDto ToDtoUpdate(this Tournoi entity)
    {
        return new CreateUpdateTournoiDto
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
    // Mapping pour le bracket d'un tournoi
    public static BracketDto ToBracketDto(this Bracket entity)
    {
        return new BracketDto
        {
            Type = entity.Type,
            Rounds = entity.Rounds.Select(r => r.ToDtoRounds()).ToList()
        };
    }
    // Mapping inverse du DTO BracketDto vers l'entité Bracket
    public static Bracket ToBracketEntity(this BracketDto dto)
    {
        return new Bracket
        {
            Type = dto.Type,
            Rounds = dto.Rounds.Select(r => r.ToEntityRounds()).ToList()
        };
    }
    // Mapping pour les rounds d'un bracket
    public static RoundDto ToDtoRounds(this Round entity)
    {
        return new RoundDto
        {
            Nom = entity.Nom,
            Matches = entity.Matches.Select(m => m.ToDtoMatches()).ToList()
        };
    }
    // Mapping inverse du DTO RoundDto vers l'entité Round
    public static Round ToEntityRounds(this RoundDto dto)
    {
        return new Round
        {
            Nom = dto.Nom,
            Matches = dto.Matches.Select(m => m.ToEntityMatches()).ToList()
        };
    }
    // Mapping pour les matches d'un round
    public static MatchDto ToDtoMatches(this Match entity)
    {
        return new MatchDto
        {
            Id = entity.Id,
            Equipe1Id = entity.Equipe1Id,
            Equipe2Id = entity.Equipe2Id,
            ScoreEquipe1 = entity.ScoreEquipe1,
            ScoreEquipe2 = entity.ScoreEquipe2,
            LimiteScore = entity.LimiteScore,
            GagnantId = entity.GagnantId,
            ProchainMatchId = entity.ProchainMatchId
        };
    }
    // Mapping inverse du DTO MatchDto vers l'entité Match
    public static Match ToEntityMatches(this MatchDto dto)
    {
        return new Match
        {
            Id = dto.Id,
            Equipe1Id = dto.Equipe1Id,
            Equipe2Id = dto.Equipe2Id,
            ScoreEquipe1 = dto.ScoreEquipe1,
            ScoreEquipe2 = dto.ScoreEquipe2,
            LimiteScore = dto.LimiteScore,
            GagnantId = dto.GagnantId,
            ProchainMatchId = dto.ProchainMatchId
        };
    }
}
