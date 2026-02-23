using ESP.Application.DTOS.Utilisateur;
using ESP.Application.Entities;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ESP.Application.UseCase;

public class RegisterUseCase : IRegisterUseCase
{
    private readonly IUtilisateurRepo _utilisateurRepository;
    private readonly IValidator<UtilisateurDto> _validator;

    public RegisterUseCase(IUtilisateurRepo utilisateurRepository, IValidator<UtilisateurDto> validator)
    {
        _utilisateurRepository = utilisateurRepository;
        _validator = validator;
    }

    public async Task<UtilisateurDto> Execute(UtilisateurDto utilisateurDto)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(utilisateurDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        var utilisateur = new Utilisateur();
        utilisateur.NomUtilisateur = utilisateurDto.NomUtilisateur;
        utilisateur.Nom = utilisateurDto.Nom;
        utilisateur.Prenom = utilisateurDto.Prenom;
        utilisateur.Adresse = utilisateurDto.Adresse;
        utilisateur.Ville = utilisateurDto.Ville;
        utilisateur.Province = utilisateurDto.Province;
        utilisateur.Telephone = utilisateurDto.Telephone;
        utilisateur.Courriel = utilisateurDto.Courriel;
        utilisateur.MotDePasse = utilisateurDto.MotDePasse;
        Utilisateur savedUtilisateur = await _utilisateurRepository.Add(utilisateur);
        new UtilisateurDto
        {
            Id = savedUtilisateur.Id,
            NomUtilisateur = savedUtilisateur.NomUtilisateur,
            Nom = savedUtilisateur.Nom,
            Prenom = savedUtilisateur.Prenom,
            Adresse = savedUtilisateur.Adresse ?? string.Empty,
            Ville = savedUtilisateur.Ville ?? string.Empty,
            Province = savedUtilisateur.Province ?? string.Empty,
            Telephone = savedUtilisateur.Telephone ?? string.Empty,
            Courriel = savedUtilisateur.Courriel,
            MotDePasse = savedUtilisateur.MotDePasse
        };
         return utilisateurDto;
    }
}
