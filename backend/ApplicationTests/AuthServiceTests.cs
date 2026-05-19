using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.Exceptions.Type;
using ESP.Application.Interfaces;
using ESP.Application.UseCases;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace ESP.Tests;
public class AuthServiceTests
{
    [Test]
    public async Task Login_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        // Arrange
        var mockRepo = new Mock<IAuthRepo>();
        var mockLogger = new Mock<ILogger<AuthLoginUseCase>>();
        var mockAccessToken = new Mock<IAccessTokenProvider>();
        var mockRefreshToken = new Mock<IRefreshTokenProvider>();
        var mockValidator = new Mock<IValidator<AuthDto>>();

        var passwordHasher = new PasswordHasher<Utilisateur>();

        var plainPassword = "Password123!";

        var user = new Utilisateur
        {
            Courriel = "test@test.com",
            MotDePasse = passwordHasher.HashPassword(
                null,
                plainPassword
            )
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<AuthDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(user.Courriel))
            .ReturnsAsync(user);

        mockAccessToken
            .Setup(t => t.CreateToken(user))
            .Returns("access-token");

        mockRefreshToken
            .Setup(r => r.Generate())
            .Returns("refresh-token");

        var useCase = new AuthLoginUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockAccessToken.Object,
            mockRefreshToken.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(
            user.Courriel,
            plainPassword
        );

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.AccessToken, Is.EqualTo("access-token"));
        Assert.That(result.RefreshToken, Is.EqualTo("refresh-token"));
    }

    [Test]
    public async Task Login_ShouldThrowUnauthorized_WhenUserDoesNotExist()
    {
        // Arrange
        var mockRepo = new Mock<IAuthRepo>();
        var mockLogger = new Mock<ILogger<AuthLoginUseCase>>();
        var mockAccessToken = new Mock<IAccessTokenProvider>();
        var mockRefreshToken = new Mock<IRefreshTokenProvider>();
        var mockValidator = new Mock<IValidator<AuthDto>>();
        var passwordHasher = new PasswordHasher<Utilisateur>();

        var plainPassword = "Password123!";
        var user = new Utilisateur
        {
            Courriel = "test@test.com",
            MotDePasse = passwordHasher.HashPassword(
                null,
                plainPassword
            )
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<AuthDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(It.IsAny<string>()))
            .ReturnsAsync((Utilisateur?)null);

        var useCase = new AuthLoginUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockAccessToken.Object,
            mockRefreshToken.Object,
            mockLogger.Object
        );

        // Act & Assert
        Assert.ThrowsAsync<UnauthorizedException>(async () =>
        {
            await useCase.Execute(
                "test@test.com",
                plainPassword
            );
        });
    }

    [Test]
    public async Task Login_ShouldThrowUnauthorized_WhenPasswordIsInvalid()
    {
        // Arrange
        var mockRepo = new Mock<IAuthRepo>();
        var mockLogger = new Mock<ILogger<AuthLoginUseCase>>();
        var mockAccessToken = new Mock<IAccessTokenProvider>();
        var mockRefreshToken = new Mock<IRefreshTokenProvider>();
        var mockValidator = new Mock<IValidator<AuthDto>>();
        var passwordHasher = new PasswordHasher<Utilisateur>();

        var correctPassword = "!3456Bonjour";
        var wrongPassword = "Password123!";
        var user = new Utilisateur
        {
            Courriel = "test@test.com",
            MotDePasse = passwordHasher.HashPassword(
                null,
                correctPassword
            )
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<AuthDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(user.Courriel))
            .ReturnsAsync(user);

        var useCase = new AuthLoginUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockAccessToken.Object,
            mockRefreshToken.Object,
            mockLogger.Object
        );

        // Act & Assert
        Assert.ThrowsAsync<UnauthorizedException>(async () =>
        {
            await useCase.Execute(
                "test@test.com",
                wrongPassword
            );
        });
    }

    [Test]
    public async Task Login_ShouldSaveRefreshToken_WhenLoginSucceeds()
    {
        // Arrange
        var mockRepo = new Mock<IAuthRepo>();
        var mockLogger = new Mock<ILogger<AuthLoginUseCase>>();
        var mockAccessToken = new Mock<IAccessTokenProvider>();
        var mockRefreshToken = new Mock<IRefreshTokenProvider>();
        var mockValidator = new Mock<IValidator<AuthDto>>();

        var passwordHasher = new PasswordHasher<Utilisateur>();

        var plainPassword = "Password123!";

        var user = new Utilisateur
        {
            Courriel = "test@test.com",
            MotDePasse = passwordHasher.HashPassword(
                null,
                plainPassword
            )
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<AuthDto>(),
                default))
            .ReturnsAsync(new ValidationResult());

        mockRepo
            .Setup(r => r.FindByEmail(user.Courriel))
            .ReturnsAsync(user);

        mockAccessToken
            .Setup(t => t.CreateToken(user))
            .Returns("access-token");

        mockRefreshToken
            .Setup(r => r.Generate())
            .Returns("refresh-token");

        var useCase = new AuthLoginUseCase(
            mockRepo.Object,
            mockValidator.Object,
            passwordHasher,
            mockAccessToken.Object,
            mockRefreshToken.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(
            user.Courriel,
            plainPassword
        );

        // Assert
        mockRepo.Verify(
            r => r.SaveRefreshToken(user),
            Times.Once
        );
    }
}
