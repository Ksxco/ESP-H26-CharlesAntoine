using ESP.Application.DTOS.Utilisateur;

namespace ESP.Application.UseCase;

public interface ICreateUtilisateurUseCase
{
    Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto);
}
