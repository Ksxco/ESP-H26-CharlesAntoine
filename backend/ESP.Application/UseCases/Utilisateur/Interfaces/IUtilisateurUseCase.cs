using ESP.Application.DTOS.Utilisateur;

namespace ESP.Application.UseCase;

public interface IUtilisateurUseCase
{
    Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto);
}
