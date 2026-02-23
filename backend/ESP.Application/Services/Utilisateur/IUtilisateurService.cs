using ESP.Application.DTOS.Utilisateur;

namespace ESP.Application.Services.Utilisateur;

public interface IUtilisateurService
{
    public Task<UtilisateurDto> GetByEmail(string email);
    public Task<UtilisateurDto> Add(UtilisateurDto utilisateurDto);
}
