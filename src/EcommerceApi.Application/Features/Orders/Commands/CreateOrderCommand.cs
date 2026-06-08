using EcommerceApi.Application.DTOs;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using EcommerceApi.Domain.Interfaces;
using MediatR;

namespace EcommerceApi.Application.Features.Orders.Commands;

public record CreateOrderCommand(
    Guid UserId,
    IEnumerable<CreateOrderItemRequest> Items) : IRequest<Guid>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order { UserId = request.UserId };

        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId)
                ?? throw new DomainException($"Produto {item.ProductId} não encontrado.");

            if (!product.IsActive)
                throw new DomainException($"Produto '{product.Name}' não está disponível.");

            if (product.Stock < item.Quantity)
                throw new InsufficientStockException(product.Name, product.Stock, item.Quantity);

            product.Stock -= item.Quantity;
            await _productRepository.UpdateAsync(product);

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price  // preço travado no momento da compra
            });
        }

        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        await _orderRepository.AddAsync(order);

        return order.Id;
    }
}