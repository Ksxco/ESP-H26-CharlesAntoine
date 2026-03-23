using ESP.Application.DTOS.Equipe;
using FluentValidation;

namespace ESP.Application.Validators;

public class EquipeValidator : AbstractValidator<CreateEquipeDto>
{
    public EquipeValidator()
    {
        RuleFor(e => e.NomEquipe)
            .NotEmpty().WithMessage("Le nom de l'équipe est requis.")
            .MaximumLength(100).WithMessage("Le nom de l'équipe ne peut pas dépasser 100 caractères.");
        RuleFor(e => e.Description)
            .MaximumLength(500).WithMessage("La description de l'équipe ne peut pas dépasser 500 caractères.");
        RuleFor(e => e.Logo)
            .MaximumLength(200).WithMessage("L'URL du logo de l'équipe ne peut pas dépasser 200 caractères.");
        RuleFor(e => e.CapitaineId)
            .GreaterThan(0).WithMessage("L'ID du capitaine doit être supérieur à zéro.");
        RuleFor(e => e.DomaineId)
            .GreaterThan(0).WithMessage("L'ID du domaine doit être supérieur à zéro.");
    }
}
