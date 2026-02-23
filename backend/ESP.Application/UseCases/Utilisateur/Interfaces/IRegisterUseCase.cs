using ESP.Application.DTOS.Utilisateur;

namespace ESP.Application.UseCase;

public interface IRegisterUseCase
{
    Task<UtilisateurDto> Execute(UtilisateurDto utilisateurDto);
}
