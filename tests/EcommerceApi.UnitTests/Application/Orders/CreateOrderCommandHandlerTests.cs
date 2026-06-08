using EcommerceApi.Application.DTOs;
using EcommerceApi.Application.Features.Orders.Commands;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using EcommerceApi.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EcommerceApi.UnitTests.Application.Orders;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
    private readonly Mock<IProductRepository> _productRepositoryMock = new();

    private CreateOrderCommandHandler CreateHandler() => new(
        _orderRepositoryMock.Object,
        _productRepositoryMock.Object);

    [Fact]
    public async Task Handle_ShouldCreateOrder_WhenStockIsSufficient()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var product = new Product
        {
            Id = productId,
            Name = "Notebook Dell",
            Price = 3500,
            Stock = 10,
            IsActive = true
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId))
            .ReturnsAsync(product);

        var command = new CreateOrderCommand(userId, new[]
        {
            new CreateOrderItemRequest(productId, 2)
        });

        // Act
        var orderId = await CreateHandler().Handle(command, CancellationToken.None);

        // Assert
        orderId.Should().NotBeEmpty();
        product.Stock.Should().Be(8); // estoque decrementado
        _orderRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowInsufficientStockException_WhenStockIsLow()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var product = new Product
        {
            Id = productId,
            Name = "Notebook Dell",
            Price = 3500,
            Stock = 1,
            IsActive = true
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId))
            .ReturnsAsync(product);

        var command = new CreateOrderCommand(Guid.NewGuid(), new[]
        {
            new CreateOrderItemRequest(productId, 5) // pede mais do que tem
        });

        // Act
        var act = async () => await CreateHandler().Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InsufficientStockException>();
        _orderRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowDomainException_WhenProductNotFound()
    {
        // Arrange
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Product?)null);

        var command = new CreateOrderCommand(Guid.NewGuid(), new[]
        {
            new CreateOrderItemRequest(Guid.NewGuid(), 1)
        });

        // Act
        var act = async () => await CreateHandler().Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*não encontrado*");
    }
}