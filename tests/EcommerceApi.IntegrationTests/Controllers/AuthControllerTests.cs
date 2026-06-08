using System.Net;
using System.Net.Http.Json;
using EcommerceApi.Application.DTOs;
using FluentAssertions;

namespace EcommerceApi.IntegrationTests.Controllers;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
        => _client = factory.CreateClient();

    [Fact]
    public async Task Register_ShouldReturn201_WhenDataIsValid()
    {
        // Arrange
        var request = new RegisterRequest("Isaac", "isaac@test.com", "Senha@123");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        body.Should().NotBeNull();
        body!.Name.Should().Be("Isaac");
        body.Role.Should().Be("Customer");
        body.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_ShouldReturn400_WhenEmailAlreadyExists()
    {
        // Arrange
        var request = new RegisterRequest("Isaac", "duplicate@test.com", "Senha@123");
        await _client.PostAsJsonAsync("/api/auth/register", request);

        // Act — tenta registrar de novo com o mesmo e-mail
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_ShouldReturn200_WhenCredentialsAreValid()
    {
        // Arrange
        var register = new RegisterRequest("Isaac", "login@test.com", "Senha@123");
        await _client.PostAsJsonAsync("/api/auth/register", register);

        var login = new LoginRequest("login@test.com", "Senha@123");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", login);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        body!.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_ShouldReturn400_WhenPasswordIsWrong()
    {
        // Arrange
        var register = new RegisterRequest("Isaac", "wrong@test.com", "Senha@123");
        await _client.PostAsJsonAsync("/api/auth/register", register);

        var login = new LoginRequest("wrong@test.com", "SenhaErrada");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", login);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}