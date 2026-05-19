using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace ESP.Tests;
public class UserServiceTests
{
    [Test]
    public async Task Register_ShouldCreateUser_WhenDataIsValid()
    {
        //Arrange
        var mockRepo = new Mock<IUtilisateurRepo>();
        var mockLogger = new Mock<ILogger<CreateUtilisateurUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUtilisateurDto>>();
        var passwordHasher = new PasswordHasher<Utilisateur>();
        var plainPassword = "Password123!";

        var user = new CreateUtilisateurDto
        {
            Prenom = "Charles",
            Nom = "Fortier",
            NomUtilisateur = "Ksaco",
            Courriel = "test@test.com",
            MotDePasse = plainPassword
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUtilisateurDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(user.Courriel))
            .ReturnsAsync((Utilisateur?)null);

        mockRepo
            .Setup(r => r.Add(It.IsAny<Utilisateur>()))
            .ReturnsAsync((Utilisateur u) => u);

        var useCase = new CreateUtilisateurUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(user);

        // Assert
        Assert.That(result, Is.Not.Null);
        mockRepo.Verify(
            r => r.Add(It.IsAny<Utilisateur>()),
            Times.Once
        );
    }

    [Test]
    public async Task Register_ShouldThrowConflictException_WhenEmailAlreadyExists()
    {
        // Arrange
        var mockRepo = new Mock<IUtilisateurRepo>();
        var mockLogger = new Mock<ILogger<CreateUtilisateurUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUtilisateurDto>>();
        var passwordHasher = new PasswordHasher<Utilisateur>();

        var user = new CreateUtilisateurDto
        {
            Prenom = "Charles",
            Nom = "Fortier",
            NomUtilisateur = "Ksaco",
            Courriel = "test@test.com",
            MotDePasse = "Password123!"
        };

        var existingUser = new Utilisateur
        {
            Courriel = user.Courriel
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUtilisateurDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(user.Courriel))
            .ReturnsAsync(existingUser);

        var useCase = new CreateUtilisateurUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockLogger.Object
        );

        // Act & Assert
        Assert.ThrowsAsync<ConflictException>(async () =>
        {
            await useCase.Execute(user);
        });
    }

    [Test]
    public async Task Register_ShouldHashPassword_WhenUserIsCreated()
    {
        // Arrange
        var mockRepo = new Mock<IUtilisateurRepo>();
        var mockLogger = new Mock<ILogger<CreateUtilisateurUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUtilisateurDto>>();
        var passwordHasher = new PasswordHasher<Utilisateur>();
        var plainPassword = "Password123!";

        var user = new CreateUtilisateurDto
        {
            Prenom = "Charles",
            Nom = "Fortier",
            NomUtilisateur = "Ksaco",
            Courriel = "test@test.com",
            MotDePasse = plainPassword
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUtilisateurDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(user.Courriel))
            .ReturnsAsync((Utilisateur?)null);

        mockRepo
            .Setup(r => r.Add(It.IsAny<Utilisateur>()))
            .ReturnsAsync((Utilisateur u) => u);

        var useCase = new CreateUtilisateurUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(user);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(
            result.MotDePasse,
            Is.Not.EqualTo(plainPassword)
        );
        var verify = passwordHasher.VerifyHashedPassword(
            null,
            result.MotDePasse,
            plainPassword
        );
        Assert.That(
            verify,
            Is.EqualTo(PasswordVerificationResult.Success)
        );
    }
}
