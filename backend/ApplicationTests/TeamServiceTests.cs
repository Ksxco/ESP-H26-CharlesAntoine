using ESP.Application.DTOS;
using ESP.Application.Entities;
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
public class TeamServiceTests
{
    [Test]
    public async Task GetTeamById_ShouldReturnTeam_WhenTeamExists()
    {
        // Arrange
        var mockRepo = new Mock<IEquipeRepo>();
        var mockLogger = new Mock<ILogger<GetEquipeByIdUseCase>>();

        var equipe = new Equipe
        {
            Id = 1,
            NomEquipe = "Costco Esport"
        };

        mockRepo
            .Setup(e => e.GetById(equipe.Id))
            .ReturnsAsync(equipe);

        var useCase = new GetEquipeByIdUseCase(
            mockRepo.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(equipe.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
    }

    [Test]
    public async Task CreateTeam_ShouldCreateTeam_WhenDataIsValid()
    {
        // Arrange
        var mockRepo = new Mock<IEquipeRepo>();
        var mockLogger = new Mock<ILogger<CreateEquipeUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUpdateEquipeDto>>();

        var equipeDto = new CreateUpdateEquipeDto
        {
            Id = 1,
            NomEquipe = "Costco Esport",
            CapitaineId = 1,
            DomaineId = 1,
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUpdateEquipeDto>(),
                default))
            .ReturnsAsync(new ValidationResult());
            

        mockRepo
            .Setup(r => r.Create(It.IsAny<Equipe>(), equipeDto.CapitaineId))
            .ReturnsAsync((Equipe e, int capitaineId) => e);

        var useCase = new CreateEquipeUseCase(
            mockRepo.Object,
            mockValidator.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(equipeDto, equipeDto.CapitaineId);
            
        // Assert
        Assert.That(result, Is.Not.Null);
        mockRepo.Verify(
            r => r.Create(It.IsAny<Equipe>(), equipeDto.CapitaineId),
            Times.Once
        );
    }

    [Test]
    public async Task UpdateTeam_ShouldUpdateTeam_WhenTeamExists()
    {
        // Arrange
        var mockRepo = new Mock<IEquipeRepo>();
        var mockLogger = new Mock<ILogger<UpdateEquipeUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUpdateEquipeDto>>();

        var originalEquipe = new Equipe
        {
            Id = 1,
            NomEquipe = "Costco Esport",
        };

        var updatedEquipe = new CreateUpdateEquipeDto
        {
            Id = 1,
            NomEquipe = "Optic",
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUpdateEquipeDto>(),
                default))
            .ReturnsAsync(new ValidationResult());
        
        mockRepo
            .Setup(t => t.GetById(originalEquipe.Id))
            .ReturnsAsync(originalEquipe);

        mockRepo
            .Setup(t => t.Update(It.IsAny<Equipe>()))
            .ReturnsAsync((Equipe e) => e);

        var useCase = new UpdateEquipeUseCase(
            mockRepo.Object,
            mockValidator.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(updatedEquipe);
            
        // Assert
        Assert.That(result.NomEquipe, Is.EqualTo("Optic"));
        mockRepo.Verify(
            r => r.Update(It.Is<Equipe>(t =>
                t.NomEquipe == "Optic"
            )),
            Times.Once
        );
    }

    [Test]
    public async Task DeleteTeam_ShouldDeleteeam_WhenTeamExists()
    {
        // Arrange
        var mockRepo = new Mock<IEquipeRepo>();
        var mockLogger = new Mock<ILogger<DeleteEquipeUseCase>>();

        var equipe = new Equipe
        {
            Id = 1,
            NomEquipe = "Costco Esport"
        };

        mockRepo
            .Setup(t => t.GetById(equipe.Id))
            .ReturnsAsync(equipe);
        
        mockRepo
            .Setup(t => t.Delete(equipe.Id));

        var useCase = new DeleteEquipeUseCase(
            mockRepo.Object,
            mockLogger.Object
        );

        // Act
        await useCase.Execute(equipe.Id);

        // Assert
        mockRepo.Verify(
            t => t.Delete(equipe.Id),
            Times.Once
        );
    }
}
