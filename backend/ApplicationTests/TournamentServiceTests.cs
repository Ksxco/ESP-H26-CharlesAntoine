using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.UseCases;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace ESP.Tests;
public class TournamentServiceTests
{
    [Test]
    public async Task GetTournamentById_ShouldReturnTournament_WhenTournamentExists()
    {
        // Arrange
        var mockRepo = new Mock<ITournoiRepo>();
        var mockLogger = new Mock<ILogger<GetTournoiByIdUseCase>>();

        var tournoi = new Tournoi
        {
            Id = 1,
            Nom = "Tournoi Rocket League"
        };

        mockRepo
            .Setup(t => t.GetById(tournoi.Id))
            .ReturnsAsync(tournoi);

        var useCase = new GetTournoiByIdUseCase(
            mockRepo.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(tournoi.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
    }

    [Test]
    public async Task CreateTournament_ShouldCreateTournament_WhenDataIsValid()
    {
        // Arrange
        var mockRepo = new Mock<ITournoiRepo>();
        var mockLogger = new Mock<ILogger<CreateTournoiUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUpdateTournoiDto>>();

        var tournoiDto = new CreateUpdateTournoiDto
        {
            Id = 1,
            Nom = "Tournoi Rocket League",
            DateDebutInscription = DateTime.UtcNow,
            DateFinInscription = DateTime.UtcNow.AddDays(7),
            DateDebutTournoi = DateTime.UtcNow.AddDays(10),
            DateFinTournoi = DateTime.UtcNow.AddDays(12),
            ResponsableId = 1,
            EtatId = 1,
            FormatId = 1,
            DisciplineId = 1,
            DomaineId = 1
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUpdateTournoiDto>(),
                default))
            .ReturnsAsync(new ValidationResult());
            

        mockRepo
            .Setup(r => r.Create(It.IsAny<Tournoi>()))
            .ReturnsAsync((Tournoi t) => t);

        var useCase = new CreateTournoiUseCase(
            mockRepo.Object,
            mockValidator.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(tournoiDto);
            
        // Assert
        Assert.That(result, Is.Not.Null);
        mockRepo.Verify(
            r => r.Create(It.IsAny<Tournoi>()),
            Times.Once
        );
    }

    [Test]
    public async Task UpdateTournament_ShouldUpdateTournament_WhenTournamentExists()
    {
        // Arrange
        var mockRepo = new Mock<ITournoiRepo>();
        var mockLogger = new Mock<ILogger<UpdateTournoiUseCase>>();
        var mockValidator = new Mock<IValidator<CreateUpdateTournoiDto>>();

        var originalTournoi = new Tournoi
        {
            Id = 1,
            Nom = "Tournoi Rocket League",
        };

        var updatedTournoi = new CreateUpdateTournoiDto
        {
            Id = 1,
            Nom = "Tournoi Valo",
        };

        mockValidator
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateUpdateTournoiDto>(),
                default))
            .ReturnsAsync(new ValidationResult());
        
        mockRepo
            .Setup(t => t.GetById(originalTournoi.Id))
            .ReturnsAsync(originalTournoi);

        mockRepo
            .Setup(t => t.Update(It.IsAny<Tournoi>()))
            .ReturnsAsync((Tournoi t) => t);

        var useCase = new UpdateTournoiUseCase(
            mockRepo.Object,
            mockValidator.Object,
            mockLogger.Object
        );

        // Act
        var result = await useCase.Execute(updatedTournoi);
            
        // Assert
        Assert.That(result.Nom, Is.EqualTo("Tournoi Valo"));
        mockRepo.Verify(
            r => r.Update(It.Is<Tournoi>(t =>
                t.Nom == "Tournoi Valo"
            )),
            Times.Once
        );
    }

    [Test]
    public async Task DeleteTournament_ShouldDeleteTournament_WhenTournamentExists()
    {
        // Arrange
        var mockRepo = new Mock<ITournoiRepo>();
        var mockLogger = new Mock<ILogger<DeleteTournoiUseCase>>();

        var tournoi = new Tournoi
        {
            Id = 1,
            Nom = "Tournoi Rocket League"
        };

        mockRepo
            .Setup(t => t.GetById(tournoi.Id))
            .ReturnsAsync(tournoi);
        
        mockRepo
            .Setup(t => t.Delete(tournoi.Id));

        var useCase = new DeleteTournoiUseCase(
            mockRepo.Object,
            mockLogger.Object
        );

        // Act
        await useCase.Execute(tournoi.Id);

        // Assert
        mockRepo.Verify(
            t => t.Delete(tournoi.Id),
            Times.Once
        );
    }
}
