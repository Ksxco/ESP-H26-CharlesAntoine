using ESP.Application.Entities;
using ESP.Application.DTOS;

public static class EquipeMapping
{
    // Mapping entre l'entité Equipe et le DTO EquipeDto
    public static EquipeDto ToDto(this Equipe entity)
    {
        return new EquipeDto
        {
            Id = entity.Id,
            NomEquipe = entity.NomEquipe,
            Description = entity.Description != null ? entity.Description : string.Empty,
            Logo = entity.Logo != null ? entity.Logo : string.Empty,
            CapitaineId = entity.CapitaineId,
            DomaineId = entity.DomaineId
        };
    }
    // Mapping inverse du DTO EquipeDto vers l'entité Equipe
    public static Equipe ToEntity(this EquipeDto dto)
    {
        return new Equipe
        {
            Id = dto.Id,
            NomEquipe = dto.NomEquipe,
            Description = dto.Description != null ? dto.Description : string.Empty,
            Logo = dto.Logo != null ? dto.Logo : string.Empty,
            CapitaineId = dto.CapitaineId,
            DomaineId = dto.DomaineId
        };
    }
    // Mapping pour la création d'une équipe (sans Id)
    public static Equipe ToEntityCreate(this CreateUpdateEquipeDto dto)
    {
        return new Equipe
        {
            Id = dto.Id,
            NomEquipe = dto.NomEquipe,
            Description = dto.Description != null ? dto.Description : string.Empty,
            Logo = dto.Logo != null ? dto.Logo : string.Empty,
            CapitaineId = dto.CapitaineId,
            DomaineId = dto.DomaineId
        };
    }
    // Mapping inverse pour la création d'une équipe (sans Id)
    public static CreateUpdateEquipeDto ToDtoCreate(this Equipe entity)
    {
        return new CreateUpdateEquipeDto
        {
            Id = entity.Id,
            NomEquipe = entity.NomEquipe,
            Description = entity.Description != null ? entity.Description : string.Empty,
            Logo = entity.Logo != null ? entity.Logo : string.Empty,
            CapitaineId = entity.CapitaineId,
            DomaineId = entity.DomaineId
        };
    }
    // Mapping pour la mise à jour d'une équipe (avec Id)
    public static Equipe ToEntityUpdate(this CreateUpdateEquipeDto dto)
    {
        return new Equipe
        {
            Id = dto.Id,
            NomEquipe = dto.NomEquipe,
            Description = dto.Description != null ? dto.Description : string.Empty,
            Logo = dto.Logo != null ? dto.Logo : string.Empty,
            CapitaineId = dto.CapitaineId,
            DomaineId = dto.DomaineId
        };
    }
    // Mapping inverse pour la mise à jour d'une équipe (avec Id)
    public static CreateUpdateEquipeDto ToDtoUpdate(this Equipe entity)
    {
        return new CreateUpdateEquipeDto
        {
            Id = entity.Id,
            NomEquipe = entity.NomEquipe,
            Description = entity.Description != null ? entity.Description : string.Empty,
            Logo = entity.Logo != null ? entity.Logo : string.Empty,
            CapitaineId = entity.CapitaineId,
            DomaineId = entity.DomaineId
        };
    }
    // Mapping pour une liste d'équipes
    public static List<EquipeDto> ToEquipeDtos(List<Equipe> entities)
    {
        return entities.Select(e => e.ToDto()).ToList();
    }
    // Mapping inverse pour une liste d'équipes
    public static List<Equipe> ToEquipeEntities(List<EquipeDto> dtos)
    {
        return dtos.Select(d => d.ToEntity()).ToList();
    }
}
