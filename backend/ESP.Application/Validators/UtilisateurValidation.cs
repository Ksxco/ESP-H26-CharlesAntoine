using ESP.Application.DTOS;
using ESP.Application.DTOS.Utilisateur;
using FluentValidation;

namespace ESP.Application.Validators;

public class UtilisateurValidation : AbstractValidator<CreateUtilisateurDto>
{
    // Validation pour la création d'un utilisateur
    public UtilisateurValidation()
    {
        RuleFor(x => x.NomUtilisateur)
            .NotEmpty().WithMessage("Le nom d'utilisateur est requis.")
            .MinimumLength(3).WithMessage("Le nom d'utilisateur doit comporter au moins 3 caractères.");
        RuleFor(x => x.Courriel)
            .NotEmpty().WithMessage("L'email est requis.")
            .EmailAddress().WithMessage("L'email doit être valide.");
        RuleFor(x => x.MotDePasse)
            .NotEmpty().WithMessage("Le mot de passe est requis.")
            .MinimumLength(6).WithMessage("Le mot de passe doit comporter au moins 6 caractères.")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$").WithMessage("Le mot de passe doit contenir au moins une lettre majuscule, une lettre minuscule et un chiffre.");
    }
}
