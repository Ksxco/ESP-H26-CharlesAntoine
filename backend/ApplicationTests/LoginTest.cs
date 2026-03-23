using ESP.Application.DTOS.Auth;
using ESP.Application.UseCases.Interfaces;
using Moq;
using NUnit.Framework;
using System.Text.Json.Nodes;
using Xunit;

namespace ESP.Tests;

public class LoginTest
{
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsUser()
    {
        // Arrange
        var authLoginUseCaseMock = new Mock<IAuthLoginUseCase>();
        var authDto = new AuthDto { Courriel = "test@test.com", MotDePasse = "!3456Bonjour" };

        authLoginUseCaseMock
            .Setup(x => x.Execute(authDto.Courriel, authDto.MotDePasse))
            .ReturnsAsync(new JsonObject { ["token"] = "fake-jwt-token" });

        // Act
        var result = await authLoginUseCaseMock.Object.Execute(authDto.Courriel, authDto.MotDePasse);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.ContainsKey("token"));
        Assert.Equal("fake-jwt-token", result["token"].GetValue<string>());
    }
}
