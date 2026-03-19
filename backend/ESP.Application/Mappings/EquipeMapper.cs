using ESP.Application.Entities;
using ESP.Application.DTOS.Equipe;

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
}
