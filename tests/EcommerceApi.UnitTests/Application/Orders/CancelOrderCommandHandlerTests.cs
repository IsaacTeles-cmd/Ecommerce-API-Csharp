using EcommerceApi.Application.Features.Orders.Commands;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using EcommerceApi.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EcommerceApi.UnitTests.Application.Orders;

public class CancelOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
    private readonly Mock<IProductRepository> _productRepositoryMock = new();

    private CancelOrderCommandHandler CreateHandler() => new(
        _orderRepositoryMock.Object,
        _productRepositoryMock.Object);

    [Fact]
    public async Task Handle_ShouldCancelOrder_AndRestoreStock()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var product = new Product { Id = productId, Stock = 8 };

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = "Pending",
            Items = new List<OrderItem>
            {
                new() { ProductId = productId, Quantity = 2 }
            }
        };

        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId))
            .ReturnsAsync(product);

        // Act
        await CreateHandler().Handle(new CancelOrderCommand(order.Id, userId), CancellationToken.None);

        // Assert
        order.Status.Should().Be("Cancelled");
        product.Stock.Should().Be(10); // estoque devolvido
        _orderRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Order>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowDomainException_WhenOrderBelongsToDifferentUser()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(), // dono diferente
            Status = "Pending",
            Items = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act
        var act = async () => await CreateHandler()
            .Handle(new CancelOrderCommand(order.Id, Guid.NewGuid()), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Acesso negado.");
    }

    [Fact]
    public async Task Handle_ShouldThrowDomainException_WhenOrderIsNotPending()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = "Shipped", // não pode cancelar
            Items = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act
        var act = async () => await CreateHandler()
            .Handle(new CancelOrderCommand(order.Id, userId), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Apenas pedidos pendentes podem ser cancelados.");
    }
}