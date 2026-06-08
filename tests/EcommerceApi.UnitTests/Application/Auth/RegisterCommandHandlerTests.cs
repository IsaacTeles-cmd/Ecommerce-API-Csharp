using EcommerceApi.Application.Features.Auth.Commands;
using EcommerceApi.Application.Interfaces;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using EcommerceApi.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EcommerceApi.UnitTests.Application.Auth;

public class RegisterCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();

    private RegisterCommandHandler CreateHandler() => new(
        _userRepositoryMock.Object,
        _passwordHasherMock.Object,
        _tokenServiceMock.Object);

    [Fact]
    public async Task Handle_ShouldReturnAuthResponse_WhenUserIsNew()
    {
        // Arrange
        var command = new RegisterCommand("Isaac", "isaac@email.com", "Senha@123");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(p => p.Hash(It.IsAny<string>()))
            .Returns("hashed_password");

        _tokenServiceMock
            .Setup(t => t.GenerateTokens(It.IsAny<User>()))
            .Returns(("access_token", "refresh_token"));

        // Act
        var result = await CreateHandler().Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("access_token");
        result.RefreshToken.Should().Be("refresh_token");
        result.Name.Should().Be("Isaac");
        result.Role.Should().Be("Customer");

        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowDomainException_WhenEmailAlreadyExists()
    {
        // Arrange
        var command = new RegisterCommand("Isaac", "isaac@email.com", "Senha@123");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new User { Email = "isaac@email.com" });

        // Act
        var act = async () => await CreateHandler().Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("E-mail já cadastrado.");

        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }
}