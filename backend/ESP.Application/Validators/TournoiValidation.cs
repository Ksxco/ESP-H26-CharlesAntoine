using ESP.Application.DTOS.Tournoi;
using FluentValidation;

namespace ESP.Application.Validators;

public class TournoiValidator : AbstractValidator<CreateTournoiDto>
{
    public TournoiValidator()
    {
        RuleFor(t => t.Nom)
            .NotEmpty().WithMessage("Le nom du tournoi est requis.")
            .MaximumLength(100).WithMessage("Le nom du tournoi ne peut pas dépasser 100 caractères.");
        RuleFor(t => t.DateDebutInscription)
            .LessThan(t => t.DateFinInscription).WithMessage("La date de début d'inscription doit être antérieure à la date de fin d'inscription.");
        RuleFor(t => t.DateDebutTournoi)
            .LessThan(t => t.DateFinTournoi).WithMessage("La date de début du tournoi doit être antérieure à la date de fin du tournoi.")
            .GreaterThan(t => t.DateFinInscription).WithMessage("La date de début du tournoi doit être postérieure à la date de fin d'inscription.");
        RuleFor(t => t.Cashprize)
            .GreaterThanOrEqualTo(0).WithMessage("Le cashprize doit être supérieur ou égal à 0.");
    }
}